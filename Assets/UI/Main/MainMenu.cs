using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent( typeof( UIDocument ) )]
public class MainMenu : MonoBehaviour
{
    UIDocument m_document;
    VisualElement m_root;

    Button m_newGameButton;
    VisualElement m_newGameExpansion;
    Button m_newGameConfirm;

    void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;

        VisualElement newGameRoot = m_root.Q<VisualElement>( "newGameButton" );
        m_newGameButton = newGameRoot.Q<Button>( "rootButton" );
        m_newGameExpansion = newGameRoot.Q<VisualElement>( "newGameExpansion" );
        m_newGameConfirm = m_newGameExpansion.Q<VisualElement>( "newGameConfirm" ).Q<Button>( "rootButton" );

        m_newGameButton.RegisterCallback<ClickEvent>( ( evt ) =>
        {
            ExpandMenu( m_newGameExpansion );
        } );

        m_newGameConfirm.RegisterCallback<ClickEvent>( ( evt ) =>
        {
            OnQuitButton();
        } );
    }

    void ExpandMenu( VisualElement _element )
    {
        _element.ToggleInClassList( "expansion-expanded" );

        if( _element != m_newGameExpansion && IsExpanded( m_newGameExpansion ) )
        {
            m_newGameExpansion.ToggleInClassList( "expansion-expanded" );
        }
    }

    bool IsExpanded( VisualElement _element ) => _element.ClassListContains( "expansion-expanded" );

    void OnQuitButton()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#endif

        Application.Quit();
    }
}
