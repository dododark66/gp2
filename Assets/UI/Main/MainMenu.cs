using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

[ RequireComponent( typeof(UIDocument) ) ]
public class MainMenu : MonoBehaviour
{
    [ SerializeField ]
    VisualTreeAsset m_buttonPreset;

    [ SerializeField ]
    private VisualTreeAsset m_controlTemplate;

    UIDocument m_document;
    VisualElement m_root;

    Button m_newGameButton;
    VisualElement m_newGameExpansion;
    Button m_newGameConfirm;


    Button m_loadGameButton;
    VisualElement m_loadGameExpansion;
    ListView m_loadGameListView;

    Button m_settingsButton;
    VisualElement m_settingsExpansion;

    Button m_quitButton;
    VisualElement m_quitExpansion;
    Button m_quitConfirm;

    void Start()
    {
        InterfaceManager.Instance.OpenMainMenu();

        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;

        VisualElement newGameRoot = m_root.Q<VisualElement>( "newGameButton" );
        VisualElement loadGameRoot = m_root.Q<VisualElement>( "loadGameButton" );
        VisualElement settingsRoot = m_root.Q<VisualElement>( "settingsButton" );
        VisualElement quitRoot = m_root.Q<VisualElement>( "quitButton" );

        m_newGameButton = newGameRoot.Q<Button>( "rootButton" );
        m_loadGameButton = loadGameRoot.Q<Button>( "rootButton" );
        m_settingsButton = settingsRoot.Q<Button>( "rootButton" );
        m_quitButton = quitRoot.Q<Button>( "rootButton" );

        m_newGameExpansion = newGameRoot.Q<VisualElement>( "newGameExpansion" );
        m_loadGameExpansion = loadGameRoot.Q<VisualElement>( "loadGameExpansion" );
        m_settingsExpansion = settingsRoot.Q<VisualElement>( "settingsExpansion" );
        m_quitExpansion = quitRoot.Q<VisualElement>( "quitExpansion" );

        m_newGameConfirm = m_newGameExpansion.Q<VisualElement>( "newGameConfirm" ).Q<Button>( "rootButton" );
        m_loadGameListView = m_loadGameExpansion.Q<ListView>( "loadGameListView" );
        m_quitConfirm = m_quitExpansion.Q<VisualElement>( "quitConfirm" ).Q<Button>( "rootButton" );

        m_newGameButton.RegisterCallback<ClickEvent>( ( _ ) => { ExpandMenu( m_newGameExpansion ); } );

        m_loadGameButton.RegisterCallback<ClickEvent>( ( _ ) => { ExpandMenu( m_loadGameExpansion ); } );

        m_settingsButton.RegisterCallback<ClickEvent>( ( _ ) => { ExpandMenu( m_settingsExpansion ); } );

        m_quitButton.RegisterCallback<ClickEvent>( ( _ ) => { ExpandMenu( m_quitExpansion ); } );

        m_newGameConfirm.RegisterCallback<ClickEvent>( ( _ ) => { OnNewGameButton(); } );

        m_quitConfirm.RegisterCallback<ClickEvent>( ( _ ) => { OnQuitButton(); } );


        List<SaveSO> saves = new();
        for( int i = 0; i < 50; i++ )
        {
            SaveSO newSave = ScriptableObject.CreateInstance<SaveSO>();
            newSave.m_saveName = $"Save #{i + 1}";
            saves.Add( newSave );
        }

        m_loadGameListView.itemsSource = saves;
        m_loadGameListView.makeItem = () => m_buttonPreset.Instantiate();
        m_loadGameListView.bindItem = ( element, index ) =>
        {
            SaveSO save = saves[ index ];

            element.style.flexGrow = 2;
            element.style.flexShrink = 0;

            element.Q<Label>( "content" ).text = save.m_saveName;
        };

        ExpandMenu( null );
        DisplayControls();
    }

    void DisplayControls()
    {
        ScrollView scrollView = m_settingsExpansion.Q<ScrollView>("controlsArea");
        scrollView.Clear();

        InputActionMap actionMap = PlayerInputHolder.Instance.m_input.currentActionMap;

        foreach( InputAction action in actionMap.actions )
        {
            if( action.name.Contains( "Look" ) || action.name.Contains( "Respawn" ) || action.name.Contains( "Next" ) || action.name.Contains( "Previous" )  ) 
                continue;
            m_controlTemplate.CloneTree( scrollView.contentContainer );
            VisualElement entry = scrollView.ElementAt( scrollView.contentContainer.childCount - 1 );
            entry.dataSource = action;

            Button remapButton = entry.Q<Button>("rootButton");
            remapButton.clicked += () => { OnRemapButton( action );};
        }

    }

    void ExpandMenu( VisualElement _element )
    {
        _element?.ToggleInClassList( "expansion-expanded" );

        if( _element != m_newGameExpansion && IsExpanded( m_newGameExpansion ) )
        {
            m_newGameExpansion.ToggleInClassList( "expansion-expanded" );
        }

        if( _element != m_loadGameExpansion && IsExpanded( m_loadGameExpansion ) )
        {
            m_loadGameExpansion.ToggleInClassList( "expansion-expanded" );
        }

        if( _element != m_settingsExpansion && IsExpanded( m_settingsExpansion ) ) 
        {
             m_settingsExpansion.ToggleInClassList( "expansion-expanded" ); 
        }

        if( _element != m_quitExpansion && IsExpanded( m_quitExpansion ) )
        {
            m_quitExpansion.ToggleInClassList( "expansion-expanded" );
        }
    }

    bool IsExpanded( VisualElement _element ) => _element.ClassListContains( "expansion-expanded" );

    async void OnNewGameButton()
    {
        try
        {
            LevelManager.Instance.DestroyElevator();
            InterfaceManager.Instance.CloseMainMenu();
            LevelManager.Instance.SpawnNextLevel();
            await LevelManager.Instance.WaitForSpawningFinished();
            PairManager.Instance.SetSpawnpoints(
                LevelManager.Instance.m_spawnPoints[ 0 ].transform,
                LevelManager.Instance.m_spawnPoints[ 1 ].transform
            );
            PairManager.Instance.SpawnPlayer1();
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            LevelManager.Instance.DespawnOldestLevel();
        }
        catch( Exception e )
        {
            Debug.LogError( e.Message );
        }
    }

    private InputActionRebindingExtensions.RebindingOperation _operation;
    void OnRemapButton( InputAction action )
    {
        action.Disable();
        _operation = action.PerformInteractiveRebinding().WithTargetBinding( 0 )
            .OnMatchWaitForAnother( 0.1f );
        _operation.Start();
        _operation.OnComplete( OnRebindOperationComplete );
    }

    void OnRebindOperationComplete( InputActionRebindingExtensions.RebindingOperation operation )
    {
        DisplayControls();
        operation.action.Enable();
        
        _operation.Cancel();
    }

    void OnQuitButton()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#endif

        Application.Quit();
    }
}