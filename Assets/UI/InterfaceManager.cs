using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class InterfaceManager : Singleton<InterfaceManager>
{
    public UIDocument m_mainMenuDocument;
    public UIDocument m_pauseMenuDocument;
    public Canvas m_hudCanvas;

    [ SerializeField ]
    private float m_hudCameraDistance = 0.5f;

    [ SerializeField ]
    private float m_hudRotationLagMultiplier = 5f;

    [ SerializeField ]
    private float m_hudRotationAngleLimit = 15f;

    private HUD m_hud;


    protected override void Awake()
    {
        base.Awake();
        m_hud = m_hudCanvas.gameObject.GetComponent<HUD>();
    }

    private void Start()
    {
        OpenMainMenu();

        if( SceneManager.GetActiveScene().name != "MainScene" )
        {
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
            cameraTransform.position + cameraTransform.forward * m_hudCameraDistance;

        Quaternion targetRot = cameraTransform.rotation;
        Quaternion smoothedRot = Quaternion.Slerp(
            m_hudCanvas.transform.rotation,
            targetRot,
            Time.deltaTime * m_hudRotationLagMultiplier
        );

        m_hudCanvas.transform.rotation = Quaternion.RotateTowards(
            targetRot,
            smoothedRot,
            m_hudRotationAngleLimit
        );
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