using Tooling.SignalLogic;
using Tooling.SignalLogic.SignalTypes;
using UnityEditor;
using UnityEngine;

namespace Tooling.Editor.SignalDebugging
{
    public class SignalDebugWindow : EditorWindow
    {
        [ MenuItem( "Tools/Signal Debug" ) ]
        public static void OpenWindow()
        {
            var window = GetWindow<SignalDebugWindow>();
            window.titleContent = new GUIContent( "Signal Debug" );
            window.Show();
        }

        private void OnGUI()
        {
            if( Event.current.type == EventType.MouseDown )
                GUI.FocusControl( null );
            
            if (Event.current.isKey)
                return;

            EditorGUILayout.Space( 5 );
            GUILayout.Label( "Signal Graph", EditorStyles.boldLabel );
            EditorGUILayout.Space( 5 );

            SignalDebugSettings.ShowSignalGraph = EditorGUILayout.Toggle(
                "Show Signal Graph",
                SignalDebugSettings.ShowSignalGraph
            );

            EditorGUILayout.Space( 10 );
            GUILayout.Label( "Scene Signal Sources", EditorStyles.boldLabel );
            EditorGUILayout.Space( 5 );

            var sources = FindObjectsByType<SignalSource>( FindObjectsSortMode.None );

            if( sources.Length == 0 )
            {
                EditorGUILayout.HelpBox( "No signal sources found in scene.", MessageType.Info );
                return;
            }

            foreach( var source in sources )
            {
                EditorGUILayout.BeginHorizontal();

                var prevColor = GUI.color;
                GUI.color = source.Value ? Color.green : Color.red;
                GUILayout.Label( "●", GUILayout.Width( 20 ) );
                GUI.color = prevColor;

                GUILayout.Label( $"{source.gameObject.name} ({source.GetType().Name})" );

                if( GUILayout.Button( "Select", GUILayout.Width( 55 ) ) )
                    Selection.activeGameObject = source.gameObject;

                EditorGUILayout.EndHorizontal();
            }
        }

        private void Update()
        {
            if( Application.isPlaying )
                Repaint();
        }
    }
}