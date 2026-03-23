using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent( typeof( UIDocument ) )]
public class MainMenu : MonoBehaviour
{
    UIDocument m_document;
    VisualElement m_root;

    void Start()
    {
        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;

        VisualElement newGameRoot = m_root.Q<VisualElement>( "newGameButton" );
        Button newGameButton = newGameRoot.Q<Button>( "rootButton" );
        VisualElement newGameExpansion = newGameRoot.Q<VisualElement>( "newGameExpansion" );

        newGameButton.RegisterCallback<ClickEvent>( ( evt ) =>
        {
            Debug.Log( "AHHHHHHHHHHHHHHHHHHHHHHHH" );
            newGameExpansion.ToggleInClassList( "expansion-expanded" );
            // newGameExpansion.ToggleInClassList( "expansion-hidden" );
        } );
    }
}
