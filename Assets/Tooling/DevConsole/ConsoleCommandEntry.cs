using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Tooling.DevConsole
{
    public class ConsoleCommandEntry
    {
        public string Name { get; }
        public string Description { get; }
        private readonly MethodInfo method;
        private readonly ParameterInfo[] parameters;
        private readonly ConsoleCommandAttribute attribute;

        public ConsoleCommandEntry( string name, string description, MethodInfo method, ConsoleCommandAttribute attribute )
        {
            Name = name;
            Description = description;
            this.method = method;
            parameters = method.GetParameters();
            this.attribute = attribute;
        }

        public string invoke( string[] args )
        {
            if( attribute.RequiresTarget )
            {
                if( args.Length == 0 ) return "This command requires a target name";

                var targetName = args[ 0 ];
                var remainingArgs = args.Skip( 1 ).ToArray();

                var targetType = parameters.Length > 0
                    ? parameters[ 0 ].ParameterType
                    : method.DeclaringType;

                var found = FindTarget( targetName, targetType );

                if( found == null ) return $"No object named '{targetName}' of type {targetType.Name} found.";

                try
                {
                    var converted = new object[ parameters.Length ];
                    for( var i = 0; i < parameters.Length; i++ )
                        converted[ i ] = Convert.ChangeType( remainingArgs[ i ], parameters[ i ].ParameterType );


                    var invokeTarget = method.IsStatic ? null : found;
                    var result = method.Invoke( invokeTarget, converted );
                    return result as string ?? "OK";
                }
                catch( Exception e )
                {
                    return $"Error: {e.InnerException?.Message ?? e.Message}";
                }
            }

            if( args.Length != parameters.Length )
                return $"Expected {parameters.Length} args, got {args.Length}. Usage: {GetUsage()}";

            try
            {
                var converted = new object[ parameters.Length ];
                for( var i = 0; i < parameters.Length; i++ )
                    converted[ i ] = Convert.ChangeType( args[ i ], parameters[ i ].ParameterType );

                var result = method.Invoke( null, converted );
                return result as string ?? "OK";
            }
            catch( Exception e )
            {
                return $"Error: {e.InnerException?.Message ?? e.Message}";
            }
        }

        private static object FindTarget( string targetName, Type targetType )
        {
            if( targetName.StartsWith( ">" ) )
                return ResolveShorthand( targetName.Substring( 1 ), targetType );

            var all = Object.FindObjectsByType( targetType, FindObjectsInactive.Exclude );
            return all.FirstOrDefault( o => o.name == targetName );
        }

        private static object ResolveShorthand( string name, Type type )
        {
            var pm = PairManager.Instance != null ? PairManager.Instance : null;
            switch( name.ToLower() )
            {
                case "self":
                case "player":
                    if( pm == null ) return null;
                    return pm.activePlayer.GetComponent( type )
                           ?? pm.activePlayer.GetComponentInChildren( type );

                case "inactive":
                    if( pm == null ) return null;
                    return pm.inactivePlayer.GetComponent( type )
                           ?? pm.inactivePlayer.GetComponentInChildren( type );

                default: return null;
            }
        }

        public string GetUsage()
        {
            var paramList = string.Join( " ", Array.ConvertAll(
                parameters, p => $"<{p.Name}:{p.ParameterType.Name}>" ) );

            if( attribute.RequiresTarget )
            {
                var targetType = parameters.Length > 0
                    ? parameters[ 0 ].ParameterType.Name
                    : method.DeclaringType?.Name;
                return $"{Name} >{targetType} {paramList}".TrimEnd();
            }

            return $"{Name} {paramList}".TrimEnd();
        }
    }
}