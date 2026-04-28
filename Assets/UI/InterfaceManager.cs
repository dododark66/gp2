using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class InterfaceManager : Singleton<InterfaceManager>
{
    public UIDocument m_mainMenuDocument;
    public UIDocument m_pauseMenuDocument;
    public Canvas m_hudCanvas;

    [ SerializeField ]
    private float m_hudRotationLagMultiplier = 5f;

    private HUD m_hud;


    protected override void Awake()
    {
        base.Awake();
        m_hud = m_hudCanvas.gameObject.GetComponent<HUD>();
    }

    private void Start()
    {
        OpenMainMenu();


        if( SceneManager.GetActiveScene().name != "MainMenu" )
        {
            Debug.Log( "closing main menu" );
            CloseMainMenu();
        }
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
                SetCrosshairText( "[ RELEASE ]" );
            }
            else if( activeGrab.currentTargetType is PlayerGrab.TargetType.Grabbable or PlayerGrab.TargetType.Player )
            {
                SetCrosshairText( "[ GRAB ]" );
            }
            else if( activeGrab.currentTargetType == PlayerGrab.TargetType.Pressable )
            {
                SetCrosshairText( "[ PRESS ]" );
            }
            else
            {
                SetCrosshairText( "[        ]" );
            }
        }
    }

    private void LateUpdate()
    {
        if( !PairManager.Instance.activePlayer )
        {
            return;
        }

        Transform cameraTransform = PairManager.Instance.activePlayer.cameraPosition;
        m_hudCanvas.transform.position =
            cameraTransform.position + cameraTransform.forward * 0.5f;

        m_hudCanvas.transform.rotation = Quaternion.Slerp( m_hudCanvas.transform.rotation, cameraTransform.rotation,
            Time.deltaTime * m_hudRotationLagMultiplier );
    }

    public void OpenMainMenu()
    {
        m_hudCanvas.enabled = false;
        m_pauseMenuDocument.enabled = false;
        m_mainMenuDocument.enabled = true;
    }

    public void CloseMainMenu()
    {
        m_mainMenuDocument.enabled = false;
        m_hudCanvas.enabled = true;
    }

    public void OpenPauseMenu()
    {
        m_hudCanvas.enabled = false;
        m_pauseMenuDocument.enabled = true;
    }

    public void ClosePauseMenu()
    {
        m_pauseMenuDocument.enabled = false;
        m_hudCanvas.enabled = true;
    }

    public void SetCrosshairText( string _text )
    {
        m_hud.SetCrosshairText( _text );
    }
}