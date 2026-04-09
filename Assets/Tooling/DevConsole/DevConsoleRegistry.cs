using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Tooling.DevConsole
{
    public static class DevConsoleRegistry
    {
        private static Dictionary<string, ConsoleCommandEntry> _commands;

        public static IReadOnlyDictionary<string, ConsoleCommandEntry> Commands
        {
            get
            {
                if( _commands == null ) Discover();
                return _commands;
            }
        }

        [ RuntimeInitializeOnLoadMethod( RuntimeInitializeLoadType.BeforeSceneLoad ) ]
        private static void Initialize()
        {
            if( _commands == null ) Discover();
        }

        private static void Discover()
        {
            _commands = new Dictionary<string, ConsoleCommandEntry>();

            var methods = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany( a => a.GetTypes() )
                .SelectMany( t => t.GetMethods(
                    BindingFlags.Static |
                    BindingFlags.Instance |
                    BindingFlags.Public |
                    BindingFlags.NonPublic ) )
                .Where( m => m.GetCustomAttribute<ConsoleCommandAttribute>() is not null );

            foreach( var method in methods )
            {
                var attr = method.GetCustomAttribute<ConsoleCommandAttribute>();
                var entry = new ConsoleCommandEntry( attr.Name, attr.Description, method, attr );
                _commands[ attr.Name ] = entry;
                Debug.Log( $"[DevConsole] Registered: {attr.Name}" );
            }
        }

        public static string ExecuteDevCommand( string input )
        {
            if( string.IsNullOrWhiteSpace( input ) ) return string.Empty;

            var parts = ParseArgs( input );
            var commandName = parts[ 0 ].ToLower();
            var args = parts.Skip( 1 ).ToArray();

            return !Commands.TryGetValue( commandName, out var command )
                ? $"Unknown command: {commandName}"
                : command.invoke( args );
        }

        public static string[] ParseArgs( string input )
        {
            var args = new List<string>();
            var current = new System.Text.StringBuilder();
            var inQuotes = false;

            foreach( var c in input )
            {
                if( c == '"' )
                {
                    inQuotes = !inQuotes;
                }
                else if( c == ' ' && !inQuotes )
                {
                    if( current.Length > 0 )
                    {
                        args.Add( current.ToString() );
                        current.Clear();
                    }
                }
                else
                {
                    current.Append( c );
                }
            }

            if( current.Length > 0 )
                args.Add( current.ToString() );

            return args.ToArray();
        }
    }
}