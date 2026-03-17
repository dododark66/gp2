using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent( typeof( UIDocument ) )]
public class MainMenu : MonoBehaviour
{
    [SerializeField] MenuSO m_menuSO;
    [SerializeField] VisualTreeAsset m_menuMemberTemplate;

    UIDocument m_document;
    VisualElement m_root;

    void Start()
    {
        int longestText = -1;
        foreach( MenuSO.MenuMember member in m_menuSO.m_members )
        {
            if( member.text.Length >= longestText )
            {
                longestText = member.text.Length;
            }
        }

        m_document = GetComponent<UIDocument>();
        m_root = m_document.rootVisualElement;

        ListView buttonList = m_root.Q<ListView>( "buttonList" );
        buttonList.itemsSource = m_menuSO.m_members;

        buttonList.makeItem = () => m_menuMemberTemplate.Instantiate();
        buttonList.bindItem = ( element, index ) =>
        {
            MenuSO.MenuMember member = m_menuSO.m_members[ index ];

            Button button = element.Q<Button>( "buttonClickable" );
            Label text = element.Q<Label>( "buttonText" );

            text.text = member.text;
            switch( member.memberType )
            {
                default: break;
                case MenuSO.MenuMemberType.Button:
                    {
                        break;
                    }
                case MenuSO.MenuMemberType.SubMenu:
                    {
                        break;
                    }
            }
        };
    }
}
