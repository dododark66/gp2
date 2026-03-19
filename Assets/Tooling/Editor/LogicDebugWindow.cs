using System.Linq;
using Tooling.Conductors;
using Tooling.SignalLogic;
using Tooling.SignalLogic.SignalTypes;
using UnityEditor;
using UnityEngine;

namespace Tooling.Editor.LogicDebugWindow
{
    public class LogicDebugWindow : EditorWindow
    {
        private string _search = "";
        private Vector2 _scroll;

        [ MenuItem( "Tools/Logic Debugger" ) ]
        public static void OpenWindow()
        {
            var window = GetWindow<LogicDebugWindow>();
            window.titleContent = new GUIContent( "Logic Debugger" );
            window.Show();
        }

        private void OnInspectorUpdate()
        {
            Repaint();
            SceneView.RepaintAll();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space( 5 );
            var newSearch = EditorGUILayout.TextField( "Search", _search );
            if( newSearch != _search )
            {
                _search = newSearch;
                Repaint();
            }

            EditorGUILayout.Space( 5 );

            SignalDebugSettings.ShowSignalGraph = EditorGUILayout.Toggle(
                "Visualize Signals",
                SignalDebugSettings.ShowSignalGraph
            );

            EditorGUILayout.Space( 3 );

            ElectricityDebugSettings.ShowElectricityGraph = EditorGUILayout.Toggle(
                "Visualize Electricity",
                ElectricityDebugSettings.ShowElectricityGraph
            );
            EditorGUILayout.Space( 1 );
            ElectricityDebugSettings.ShowInfluencePreview = EditorGUILayout.Toggle(
                "Visualize Influence Preview",
                ElectricityDebugSettings.ShowInfluencePreview
            );

            EditorGUILayout.Space( 3 );

            _scroll = EditorGUILayout.BeginScrollView( _scroll );

            DrawSignalSection();
            EditorGUILayout.Space( 10 );
            DrawElecticitySection();

            EditorGUILayout.EndScrollView();
        }

        private void DrawSignalSection()
        {
            GUILayout.Label( "Signals", EditorStyles.boldLabel );
            EditorGUILayout.Space( 3 );

            var sources = FindObjectsByType<SignalSource>( FindObjectsSortMode.None )
                .Where( s => string.IsNullOrEmpty( _search ) ||
                             s.gameObject.name.ToLower().Contains( _search.ToLower() ) )
                .ToArray();

            if( sources.Length == 0 )
            {
                EditorGUILayout.HelpBox( "No SignalSources found", MessageType.Info );
                return;
            }

            foreach( var source in sources )
            {
                DrawEntry( source.gameObject
                    , source.GetType().Name
                    , source.Value
                    , Color.green
                    , Color.red
                    , GetConnectionCount( source )
                );
            }
        }

        private void DrawElecticitySection()
        {
            GUILayout.Label( "Electricity Graph", EditorStyles.boldLabel );

            EditorGUILayout.Space( 3 );

            var conductors = FindObjectsByType<Conductor>( FindObjectsSortMode.None )
                .Where( c => string.IsNullOrEmpty( _search ) ||
                             c.gameObject.name.ToLower().Contains( _search.ToLower() ) )
                .ToArray();

            if( conductors.Length == 0 )
            {
                EditorGUILayout.HelpBox( "No Conductors found", MessageType.Info );
                return;
            }

            foreach( var conductor in conductors )
                DrawEntry( conductor.gameObject
                    , conductor.IsPowered ? "Powered" : "Unpowered"
                    , conductor.IsPowered
                    , Color.softYellow
                    , Color.cyan
                    , conductor.Touching.Count
                );
        }

        private void DrawEntry( GameObject obj
            , string typeName
            , bool active
            , Color activeColor
            , Color inactiveColor
            , int connections )
        {
            EditorGUILayout.BeginHorizontal();

            var prevColor = GUI.color;
            GUI.color = active ? activeColor : inactiveColor;
            GUILayout.Label( "●", GUILayout.Width( 20 ) );
            GUI.color = prevColor;

            GUILayout.Label( $"{obj.name} ({typeName})" );
            GUILayout.FlexibleSpace();
            GUILayout.Label( $"{connections} connections", GUILayout.Width( 100 ) );

            if( GUILayout.Button( "Select", GUILayout.Width( 55 ) ) )
                Selection.activeGameObject = obj;

            EditorGUILayout.EndHorizontal();
        }

        private int GetConnectionCount( SignalSource source )
        {
            var receivers = FindObjectsByType<SignalReceiver>( FindObjectsSortMode.None );
            var count = 0;
            foreach( var receiver in receivers )
                if( receiver.Inputs.Contains( source ) )
                    count++;
            return count;
        }

        private void Update()
        {
            if( Application.isPlaying )
                Repaint();
        }
    }
}