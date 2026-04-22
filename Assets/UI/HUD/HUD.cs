using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    private Canvas m_canvas;

    [ SerializeField ]
    private TMP_Text m_crosshairText;

    private void Start()
    {
        m_canvas = GetComponent<Canvas>();
    }

    public void SetCrosshairText( string _text )
    {
        m_crosshairText.text = _text;
    }
}