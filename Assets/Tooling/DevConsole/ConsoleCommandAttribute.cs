using System;

/*
 * Usage:
 * add the attribute to your method, you have an optional requires target
 * for when you're invoking object bound methods.
 *
 * otherwise only works on static methods, have fun lmao.
 */

namespace Tooling.DevConsole
{
    [ AttributeUsage( AttributeTargets.Method, AllowMultiple = false ) ]
    public class ConsoleCommandAttribute : Attribute
    {
        public string Name { get; }
        public string Description { get; }
        public bool RequiresTarget { get; }

        public ConsoleCommandAttribute( string name, string description, bool requiresTarget = false )
        {
            Name = name.ToLower();
            Description = description;
            RequiresTarget = requiresTarget;
        }
    }
}