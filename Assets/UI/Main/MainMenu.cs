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

        Button button = m_root.Q<Button>( "buttonClickable" );
        VisualElement expansion = m_root.Q<VisualElement>( "buttonExpansion" );

        button.RegisterCallback<ClickEvent>( ( evt ) =>
        {
            expansion.ToggleInClassList("expansion-expanded");
        } );
    }
}
