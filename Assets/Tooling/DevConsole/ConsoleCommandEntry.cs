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
        private readonly MethodInfo _method;
        private readonly ParameterInfo[] _parameters;
        private readonly ConsoleCommandAttribute _attribute;

        public ConsoleCommandEntry( string name, string description, MethodInfo method, ConsoleCommandAttribute attribute )
        {
            Name = name;
            Description = description;
            this._method = method;
            _parameters = method.GetParameters();
            _attribute = attribute;
        }

        public string invoke( string[] args )
        {
            if( _attribute.RequiresTarget )
            {
                if( args.Length == 0 ) return "This command requires a target name";

                var targetName = args[ 0 ];
                var remainingArgs = args.Skip( 1 ).ToArray();

                var targetType = _parameters[ 0 ].ParameterType;
                var found = FindTarget( targetName, targetType );

                if( found == null ) return $"No object named '{targetName}' of type {targetType.Name} found.";

                try
                {
                    var converted = new object[ _parameters.Length ];
                    converted[ 0 ] = found;
                    for( var i = 1; i < _parameters.Length; i++ )
                        converted[ i ] = Convert.ChangeType( remainingArgs[ i - 1 ], _parameters[ i ].ParameterType );

                    var result = _method.Invoke( null, converted );
                    return result as string ?? "OK";
                }
                catch( Exception e )
                {
                    return $"Error: {e.InnerException?.Message ?? e.Message}";
                }
            }

            if( args.Length != _parameters.Length )
                return $"Expected {_parameters.Length} args, got {args.Length}. Usage: {GetUsage()}";

            try
            {
                var converted = new object[ _parameters.Length ];
                for( var i = 0; i < _parameters.Length; i++ )
                    converted[ i ] = Convert.ChangeType( args[ i ], _parameters[ i ].ParameterType );

                var result = _method.Invoke( null, converted );
                return result as string ?? "OK";
            }
            catch( Exception e )
            {
                return $"Error: {e.InnerException?.Message ?? e.Message}";
            }
        }

        private static object FindTarget( string targetName, Type targetType )
        {
            var all = Object.FindObjectsByType( targetType, FindObjectsInactive.Exclude );
            return all.FirstOrDefault( o => o.name == targetName );
        }

        public string GetUsage()
        {
            var paramList = string.Join( " ", Array.ConvertAll(
                _parameters, p => $"<{p.Name}:{p.ParameterType.Name}>" )
            );
            return $"{Name} {paramList}";
        }
    }
}