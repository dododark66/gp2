using Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tooling.DevConsole
{
    public class StandardConsoleCommands
    {

        [ ConsoleCommand( "spawn", "Spawn a prefab by name at player position" ) ]
        public static string Spawn( string prefabName )
        {
            var prefab = Resources.Load<GameObject>( prefabName );
            if( prefab == null ) return $"No prefab named '{prefabName}' found in Resources.";

            var pm = Object.FindAnyObjectByType<PairManager>();
            var player = pm.activePlayer;
            var position = player != null ? player.cameraPosition.position + player.cameraPosition.forward * 2f : Vector3.zero;
            Object.Instantiate( prefab, position, Quaternion.identity );
            return $"Spawned {prefabName}";
        }

        [ConsoleCommand("rePos", "Resets the position of the player to an available spawn point.")]
        public static string resetPos()
        {
            return null;
        }
    }
}