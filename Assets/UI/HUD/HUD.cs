using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class HUD : MonoBehaviour
{
    private UIDocument m_UIDocument;

    private Label m_crosshairText;
    private VisualElement m_crosshairRoot;

    private void Start()
    {
        StartCoroutine( Initialize() );
    }

    private IEnumerator Initialize()
    {
        m_UIDocument = GetComponent<UIDocument>();

        while( m_UIDocument.rootVisualElement == null )
        {
            yield return null;
        }
        
        m_crosshairRoot = m_UIDocument.rootVisualElement.Q<VisualElement>( "crosshair-root" );
        m_crosshairText = m_crosshairRoot.Q<Label>( "content" );
    }

    public void SetCrosshairText( string _text )
    {
        m_crosshairText.text = _text;
    }
}