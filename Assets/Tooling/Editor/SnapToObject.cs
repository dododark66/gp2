using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEngine;

namespace Tooling.Editor
{
    public static class MatchTransformShortcut
    {
        [ Shortcut( "Match Position To Last Selected" ) ]
        private static void MatchPosition()
        {
            var selected = Selection.gameObjects;
            if( selected.Length < 2 )
            {
                Debug.LogWarning( "Select at least 2 objects. The LAST selected is the target." );
                return;
            }

            var target = selected[ ^1 ].transform;

            // Undo support — important, you'll want this
            for( var i = 0; i < selected.Length - 1; i++ )
            {
                Undo.RecordObject( selected[ i ].transform, "Match Position" );
                selected[ i ].transform.position = target.position;
            }
        }
    }
}