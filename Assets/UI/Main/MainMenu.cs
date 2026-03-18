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
    }
}
