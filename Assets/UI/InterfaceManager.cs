using System;
using UnityEngine.UIElements;

public class InterfaceManager : Singleton<InterfaceManager>
{
    public UIDocument m_mainMenuDocument;
    public UIDocument m_pauseMenuDocument;
    public UIDocument m_hudDocument;

    private HUD m_hud;

    protected override void Awake()
    {
        base.Awake();
        m_hud = m_hudDocument.GetComponent<HUD>();
        m_hudDocument.enabled = false;
        m_pauseMenuDocument.enabled = false;
        m_mainMenuDocument.enabled = false;
    }

    private void Update()
    {
        if( PairManager.Instance.activePlayer )
        {
            PlayerGrab activeGrab = PairManager.Instance.activePlayer.grab;
            if( activeGrab is null )
            {
                return;
            }

            if( activeGrab.isHolding )
            {
                SetCrosshairText( "RELEASE" );
            }
            else if( activeGrab.currentTargetType is PlayerGrab.TargetType.Grabbable or PlayerGrab.TargetType.Player )
            {
                SetCrosshairText( "GRAB" );
            }
            else if( activeGrab.currentTargetType == PlayerGrab.TargetType.Pressable )
            {
                SetCrosshairText( "PRESS" );
            }
            else
            {
                SetCrosshairText( "" );
            }
        }
    }

    public void OpenMainMenu()
    {
        m_hudDocument.enabled = false;
        m_pauseMenuDocument.enabled = false;
        m_mainMenuDocument.enabled = true;
    }

    public void CloseMainMenu()
    {
        m_mainMenuDocument.enabled = false;
        m_hudDocument.enabled = true;
    }

    public void OpenPauseMenu()
    {
        m_hudDocument.enabled = false;
        m_pauseMenuDocument.enabled = true;
    }

    public void ClosePauseMenu()
    {
        m_pauseMenuDocument.enabled = false;
        m_hudDocument.enabled = true;
    }

    public void SetCrosshairText( string _text )
    {
        m_hud.SetCrosshairText( _text );
    }
}