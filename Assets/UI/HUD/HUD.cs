using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    private Canvas m_canvas;

    [ SerializeField ]
    private TMP_Text m_crosshairText;

    [ SerializeField ]
    private GameObject m_backpackPreview;

    private GameObject m_backpackTarget;

    private void Start()
    {
        if( !m_backpackPreview )
        {
            m_backpackPreview = GameObject.Find( "BackpackPreview" );
        }

        m_backpackTarget = m_backpackPreview.transform.Find( "Target" ).gameObject;

        m_canvas = GetComponent<Canvas>();
    }

    public void SetCrosshairText( string _text )
    {
        m_crosshairText.text = _text;
    }

    public void SetBackpackItem()
    {
    }

    public void ClearBackpack()
    {
    }
}