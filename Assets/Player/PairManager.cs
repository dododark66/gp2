using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

public class PairManager : MonoBehaviour
{
    [ Header( "References" ) ]
    [ SerializeField, AssetsOnly ]
    private GameObject m_playerPrefab;

    [ SerializeField, AssetsOnly ]
    private GameObject m_playerModelA;

    [ SerializeField, AssetsOnly ]
    private GameObject m_playerModelB;

    [ Header( "Transition Settings" ) ]
    [ SerializeField ]
    private float transitionDuration;

    [ SerializeField ]
    private AnimationCurve swapCurve = AnimationCurve.EaseInOut( 0, 0, 1, 1 );

    [SerializeField]
    private Transform spawnpoint1, spawnpoint2;

    [ ReadOnly ]
    public PlayerMovement activePlayer;

    [ ReadOnly ]
    public PlayerMovement inactivePlayer;

    private bool isCameraTransitioning;

    private bool pressed;

    private PlayerCamera playerCamera;
    private Camera mainCamera;

    void Start()
    {
        PlayerInput playerInput = PlayerInputHolder.Instance.m_input;

        playerInput.actions[ "Interact" ].performed += onSwapPressed;
        playerInput.actions[ "Interact" ].canceled += onSwapPressed;

        playerCamera = GetComponent<PlayerCamera>();
        playerCamera.BindPlayerInput( playerInput );

        mainCamera = Camera.main;

        GameObject playerA = Instantiate( m_playerPrefab, spawnpoint1.position, Quaternion.identity );
        GameObject playerB = Instantiate( m_playerPrefab, spawnpoint2.position, Quaternion.identity );

        PlayerBodySpawner playerABodySpawner = playerA.GetComponent<PlayerBodySpawner>();
        PlayerBodySpawner playerBBodySpawner = playerB.GetComponent<PlayerBodySpawner>();

        playerABodySpawner.m_model = m_playerModelA;
        playerBBodySpawner.m_model = m_playerModelB;

        playerABodySpawner.SpawnBody();
        playerBBodySpawner.SpawnBody();

        PlayerBodyRefs playerABodyRefs = playerA.GetComponentInChildren<PlayerBodyRefs>();
        PlayerBodyRefs playerBBodyRefs = playerB.GetComponentInChildren<PlayerBodyRefs>();

        activePlayer = playerA.GetComponent<PlayerMovement>();
        inactivePlayer = playerB.GetComponent<PlayerMovement>();
        


        activePlayer.cameraPosition = playerABodyRefs.m_cameraPosition.transform;
        inactivePlayer.cameraPosition = playerBBodyRefs.m_cameraPosition.transform;
        activePlayer.playerModel = playerABodyRefs.m_body.transform;
        inactivePlayer.playerModel = playerBBodyRefs.m_body.transform;
        activePlayer.playerColl = playerABodyRefs.m_body.GetComponent<CapsuleCollider>();
        inactivePlayer.playerColl = playerBBodyRefs.m_body.GetComponent<CapsuleCollider>();
        activePlayer.backPackPos = playerABodyRefs.m_backPack.transform;
        inactivePlayer.backPackPos = playerBBodyRefs.m_backPack.transform;
        activePlayer.other = inactivePlayer;
        inactivePlayer.other = activePlayer;

        activePlayer.SetupGrab();
        inactivePlayer.SetupGrab();
        
        activePlayer.backPack = playerA.GetComponent<PlayerBackpack>();
        inactivePlayer.backPack = playerB.GetComponent<PlayerBackpack>();

        inactivePlayer.setActive( false );
        activePlayer.setActive( true );
        activePlayer.BindPlayerInput( PlayerInputHolder.Instance.m_input );

        playerCamera.cameraPosition = activePlayer.cameraPosition;
        playerCamera.playerRotation = activePlayer.playerModel;

        AttachInstant( activePlayer );
    }

    void Update()
    {
        if( pressed )
        {
            pressed = false;
            swap();
        }

        if( activePlayer.backPack.playerDeployed )
        {
            activePlayer.backPack.playerDeployed = false;
            swap();
        }
    }

    private void AttachInstant( PlayerMovement player )
    {
        playerCamera.cameraPosition = player.cameraPosition;
        playerCamera.transform.localRotation = player.cameraPosition.rotation;
    }

    public void onSwapPressed( InputAction.CallbackContext ctx )
    {
        pressed = ctx.ReadValueAsButton();
    }

    private void swap()
    {
        if( isCameraTransitioning || !inactivePlayer.thisPlayerSwitchable)
            return;
        PlayerMovement previousActive = activePlayer;
        
        previousActive.setActive( false );
        activePlayer = inactivePlayer;
        inactivePlayer = previousActive;
        activePlayer.BindPlayerInput( PlayerInputHolder.Instance.m_input);
        
        StartCoroutine( SwapCamera( previousActive, activePlayer ) );
    }

    IEnumerator SwapCamera( PlayerMovement from, PlayerMovement to )
    {
        isCameraTransitioning = true;
        Transform fromPos = from.cameraPosition;
        Transform toPos = to.cameraPosition;

        playerCamera.cameraPosition = null;
        playerCamera.playerRotation = null;

        float startPitch = fromPos.transform.rotation.eulerAngles.x;
        float endPitch = toPos.transform.rotation.eulerAngles.x;
        float startYaw = fromPos.transform.rotation.eulerAngles.y;
        float endYaw = toPos.transform.rotation.eulerAngles.y;
        if( startPitch > 180 )
        {
            startPitch -= 360;
        }

        if( endPitch > 180 )
        {
            endPitch -= 360;
        }

        Vector3 startPos = fromPos.position;

        float time = 0.0f;
        while( time < 1.0f )
        {
            time += Time.deltaTime / transitionDuration;
            float eased = swapCurve.Evaluate( time );

            mainCamera.transform.position = Vector3.Lerp( startPos, toPos.position, eased );
            if( time > 0.5f )
            {
                float rot = Mathf.InverseLerp( 0.5f, 1.0f, time );
                float rotEased = swapCurve.Evaluate( rot );

                float currentPitch = Mathf.LerpAngle( startPitch, endPitch, rotEased );
                float currentYaw = Mathf.LerpAngle( startYaw, toPos.transform.rotation.eulerAngles.y, rotEased );
                mainCamera.transform.rotation = Quaternion.Euler( currentPitch, currentYaw, 0.0f );
            }

            yield return null;
        }

        playerCamera.currentY = endPitch;
        playerCamera.currentX = endYaw;
        playerCamera.playerRotation = to.playerModel;
        playerCamera.cameraPosition = toPos;
        to.setActive( true );
        isCameraTransitioning = false;
    }
}