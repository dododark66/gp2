using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tooling.DevConsole
{
    public class DevConsoleWindow : MonoBehaviour
    {
        [ Header( "Settings" ) ]
        [ SerializeField ]
        private int maxLogLines = 100;

        [ SerializeField ]
        private float consoleHeightPercent = 0.3f;

        [ SerializeField ]
        private PlayerInput playerInput;

        private bool initialized;
        private bool isOpen;
        private string input = string.Empty;
        private readonly List<LogEntry> log = new();
        private Vector2 scrollPosition;
        private bool focusInput;

        private readonly List<string> history = new();
        private int historyIndex = -1;
        private const int MaxHistory = 3;
        private const string HistoryKey = "DevConsole_History";

        private static readonly Color ColorOutput = new(0.8f, 0.8f, 0.8f);
        private static readonly Color ColorError = new(1f, 0.4f, 0.4f);
        private static readonly Color ColorInput = new(0.6f, 1f, 0.6f);
        private static readonly Color ColorSystem = new(0.6f, 0.8f, 1f);

        private void Awake()
        {
            Application.logMessageReceived += OnUnityLog;
            LoadHistory();
            Log( "Dev console ready. Type 'help' for commands.", LogType.System );
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnUnityLog;
            SaveHistory();
        }

        private void SaveHistory()
        {
            for( var i = 0; i < history.Count; i++ )
                PlayerPrefs.SetString( $"{HistoryKey}_{i}", history[ i ] );
            PlayerPrefs.SetInt( $"{HistoryKey}_count", history.Count );
            PlayerPrefs.Save();
        }

        private void LoadHistory()
        {
            var count = PlayerPrefs.GetInt( $"{HistoryKey}_count", 0 );
            for( var i = 0; i < count; i++ )
            {
                var entry = PlayerPrefs.GetString( $"{HistoryKey}_{i}", string.Empty );
                if( !string.IsNullOrEmpty( entry ) )
                    history.Add( entry );
            }
        }

        private void Update()
        {
            if( Keyboard.current.backquoteKey.wasPressedThisFrame )
                ToggleConsole();
        }

        private void OnGUI()
        {
            if( !isOpen ) return;

            var consoleHeight = Screen.height * consoleHeightPercent;
            var consoleRect = new Rect( 0, 0, Screen.width, consoleHeight );

            GUI.Box( consoleRect, GUIContent.none );

            GUILayout.BeginArea( new Rect( 4, 4, Screen.width - 8, Screen.height - 8 ) );

            if( !string.IsNullOrWhiteSpace( DevConsoleTarget.CurrentTargetName ) )
            {
                GUILayout.BeginHorizontal();
                var prev = GUI.color;
                GUI.color = ColorSystem;
                GUILayout.Label( $"Looking at: {DevConsoleTarget.CurrentTargetName}" );
                GUI.color = prev;
                GUILayout.FlexibleSpace();
                if( GUILayout.Button( "Use", GUILayout.Width( 40 ) ) )
                    input += DevConsoleTarget.CurrentTargetName;
                GUILayout.EndHorizontal();
            }

            var targetRowHeight = !string.IsNullOrWhiteSpace( DevConsoleTarget.CurrentTargetName ) ? 22f : 0f;
            var logHeight = consoleHeight - 36 - targetRowHeight;
            scrollPosition = GUILayout.BeginScrollView( scrollPosition, GUILayout.Height( logHeight ) );

            foreach( var entry in log )
            {
                var prev = GUI.color;
                GUI.color = entry.Type switch
                {
                    LogType.Error => ColorError,
                    LogType.System => ColorSystem,
                    LogType.Input => ColorInput,
                    _ => ColorOutput
                };
                GUILayout.Label( entry.Message );
                GUI.color = prev;
            }

            GUILayout.EndScrollView();

            var upPressed = Event.current.type == EventType.KeyDown
                            && Event.current.keyCode == KeyCode.UpArrow;

            if( upPressed && history.Count > 0 )
            {
                historyIndex = (historyIndex + 1) % history.Count;
                input = history[ history.Count - 1 - historyIndex ];
                Event.current.Use();
            }

            var enterPressed = Event.current.type == EventType.KeyDown
                               && Event.current.keyCode == KeyCode.Return;


            GUILayout.BeginHorizontal();
            GUILayout.Label( ">", GUILayout.Width( 16 ) );

            GUI.SetNextControlName( "ConsoleInput" );
            input = GUILayout.TextField( input );

            if( focusInput )
            {
                GUI.FocusControl( "ConsoleInput" );
                focusInput = false;
            }

            if( GUILayout.Button( "Submit", GUILayout.Width( 60 ) ) ||
                (enterPressed && GUI.GetNameOfFocusedControl() == "ConsoleInput") )
            {
                Submit();
                if( enterPressed ) Event.current.Use();
            }

            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void ToggleConsole()
        {
            isOpen = !isOpen;
            if( isOpen )
            {
                if( !initialized )
                {
                    DevConsoleRegistry.Discover();
                    initialized = true;
                }

                focusInput = true;
                playerInput?.DeactivateInput();
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                input = string.Empty;
                playerInput?.ActivateInput();
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
        }

        private void Submit()
        {
            if( string.IsNullOrWhiteSpace( input ) ) return;

            if( history.Count == 0 || history[ ^1 ] != input )
            {
                history.Add( input );
                if( history.Count > MaxHistory )
                    history.RemoveAt( 0 );
            }

            historyIndex = -1;

            Log( $"> {input}", LogType.Input );
            var result = DevConsoleRegistry.ExecuteDevCommand( input );
            if( !String.IsNullOrEmpty( result ) )
                Log( result );

            input = string.Empty;
            GUI.FocusControl( null );
            focusInput = true;
            scrollPosition.y = float.MaxValue;
        }

        private void OnUnityLog( string message, string stackTrace, UnityEngine.LogType type )
        {
            var logType = type switch
            {
                UnityEngine.LogType.Error or UnityEngine.LogType.Exception => LogType.Error,
                UnityEngine.LogType.Warning => LogType.Warning,
                _ => LogType.Output
            };
            Log( message, logType );
        }

        private void Log( string message, LogType type = LogType.Output )
        {
            log.Add( new LogEntry( message, type ) );
            if( log.Count > maxLogLines ) log.RemoveAt( 0 );
            scrollPosition.y = float.MaxValue;
        }

        private enum LogType
        {
            Output,
            Error,
            Warning,
            Input,
            System
        }

        private readonly struct LogEntry
        {
            public readonly string Message;
            public readonly LogType Type;

            public LogEntry( string message, LogType type )
            {
                Message = message;
                Type = type;
            }
        }
    }
}