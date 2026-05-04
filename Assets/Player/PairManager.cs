using System.Collections;
using FMODUnity;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[ RequireComponent( typeof(PlayerCamera) ) ]
public class PairManager : Singleton<PairManager>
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

    [ SerializeField ]
    private Transform spawnpoint1, spawnpoint2;

    [ Header( "Settings" ) ]
    [ SerializeField ]
    private bool autoSpawnPlayers = true;

    [ SerializeField ]
    private bool spawnBoth = true;

    [ Header( "Debug" ) ]
    [ ReadOnly ]
    public PlayerClass activePlayer;

    [ ReadOnly ]
    public PlayerClass inactivePlayer;

    public bool forceSwap;
    public bool bothPlayersActive;

    public DeathScreen deathScreen;

    private bool isCameraTransitioning;

    private bool pressed;

    public PlayerCamera playerCamera;
    private Camera mainCamera;
    private StudioListener studioListener;

    [ HideInInspector ]
    public UnityEvent<PlayerClass> OnPlayerSwap;

    [ HideInInspector ]
    public UnityEvent<PlayerClass> OnPlayerSpawn;

    protected override void Awake()
    {
        base.Awake();
        OnPlayerSwap = new UnityEvent<PlayerClass>();
        OnPlayerSpawn = new UnityEvent<PlayerClass>();
    }

    void Start()
    {
        if( LevelManager.Instance )
        {
            LevelManager.Instance.OnLevelReset.AddListener( ( _, _ ) =>
            {
                ResetPlayers();
            } );

            LevelManager.Instance.OnLevelSpawned.AddListener( ( _, _ ) =>
            {
                SetSpawnpoints( LevelManager.Instance.m_spawnPoints[ 0 ].transform,
                    LevelManager.Instance.m_spawnPoints[ 1 ].transform );
            } );
        }

        PlayerInput playerInput = PlayerInputHolder.Instance.m_input;

        playerInput.actions[ "Interact" ].performed += onSwapPressed;
        playerInput.actions[ "Interact" ].canceled += onSwapPressed;

        playerCamera = GetComponent<PlayerCamera>();
        playerCamera.BindPlayerInput( playerInput );

        mainCamera = Camera.main;
        if( mainCamera != null )
        {
            studioListener = mainCamera.gameObject.GetComponent<StudioListener>();
        }

        if( autoSpawnPlayers )
        {
            if( spawnBoth )
            {
                SpawnPlayers();
            }
            else
            {
                SpawnPlayer1();
            }
        }
    }

    void Update()
    {
        if( pressed )
        {
            pressed = false;
            swap();
        }

        if( activePlayer && activePlayer.backPack.playerDeployed )
        {
            activePlayer.backPack.playerDeployed = false;
            swap();
        }

        if( forceSwap )
        {
            forceSwap = false;
            swap();
        }
    }

    public void SpawnPlayer1()
    {
        GameObject playerA = Instantiate( m_playerPrefab, spawnpoint1 ? spawnpoint1.position : new Vector3(),
            Quaternion.identity );
        PlayerBodySpawner playerABodySpawner = playerA.GetComponent<PlayerBodySpawner>();
        playerABodySpawner.m_model = m_playerModelA;
        playerABodySpawner.SpawnBody();
        PlayerBodyRefs playerABodyRefs = playerA.GetComponentInChildren<PlayerBodyRefs>();

        activePlayer = playerA.GetComponent<PlayerClass>();
        inactivePlayer = null;
        activePlayer.input = activePlayer.gameObject.AddComponent<PlayerInputClass>();
        activePlayer.cameraPosition = playerABodyRefs.m_cameraPosition.transform;
        activePlayer.playerModel = playerABodyRefs.m_body.transform;
        activePlayer.playerColl = playerABodyRefs.m_body.GetComponent<CapsuleCollider>();
        activePlayer.backPackPos = playerABodyRefs.m_backPack.transform;
        activePlayer.animator = playerABodyRefs.m_animator;
        activePlayer.viewModelAnimator = playerABodyRefs.m_viewModelAnimator;
        activePlayer.modelHead = playerABodyRefs.m_modelHead;
        activePlayer.modelNeck = playerABodyRefs.m_modelNeck;
        activePlayer.otherPlayer = inactivePlayer;

        activePlayer.SetupGrab();

        activePlayer.backPack = playerA.GetComponent<PlayerBackpack>();

        activePlayer.bodyRenderer = playerABodyRefs.m_renderer;
        activePlayer.viewModel = playerABodyRefs.m_viewModel;

        activePlayer.setActive( true );
        activePlayer.input.BindPlayerInput();

        playerCamera.cameraPosition = activePlayer.cameraPosition;
        playerCamera.playerRotation = activePlayer.playerModel;


        AttachInstant( activePlayer );
        studioListener.AttenuationObject = activePlayer.gameObject;
        bothPlayersActive = false;
        OnPlayerSpawn.Invoke( activePlayer );
    }

    public void SpawnPlayer2( Transform spawnPoint )
    {
        spawnpoint2 = spawnPoint;
        GameObject playerB = Instantiate( m_playerPrefab, spawnpoint2 ? spawnpoint2.position : new Vector3(),
            Quaternion.identity );
        PlayerBodySpawner playerBBodySpawner = playerB.GetComponent<PlayerBodySpawner>();
        playerBBodySpawner.m_model = m_playerModelB;
        playerBBodySpawner.SpawnBody();
        PlayerBodyRefs playerBBodyRefs = playerB.GetComponentInChildren<PlayerBodyRefs>();

        inactivePlayer = playerB.GetComponent<PlayerClass>();

        inactivePlayer.input = inactivePlayer.gameObject.AddComponent<PlayerInputClass>();

        inactivePlayer.cameraPosition = playerBBodyRefs.m_cameraPosition.transform;
        inactivePlayer.playerModel = playerBBodyRefs.m_body.transform;
        inactivePlayer.playerColl = playerBBodyRefs.m_body.GetComponent<CapsuleCollider>();
        inactivePlayer.backPackPos = playerBBodyRefs.m_backPack.transform;
        inactivePlayer.animator = playerBBodyRefs.m_animator;
        inactivePlayer.viewModelAnimator = playerBBodyRefs.m_viewModelAnimator;
        inactivePlayer.modelHead = playerBBodyRefs.m_modelHead;
        inactivePlayer.modelNeck = playerBBodyRefs.m_modelNeck;
        inactivePlayer.otherPlayer = activePlayer;
        activePlayer.otherPlayer = inactivePlayer;

        inactivePlayer.SetupGrab();

        inactivePlayer.backPack = playerB.GetComponent<PlayerBackpack>();

        inactivePlayer.bodyRenderer = playerBBodyRefs.m_renderer;
        inactivePlayer.viewModel = playerBBodyRefs.m_viewModel;
        bothPlayersActive = true;

        OnPlayerSpawn.Invoke( inactivePlayer );

        swap();
    }

    public void SpawnPlayers()
    {
        GameObject playerA = Instantiate( m_playerPrefab, spawnpoint1 ? spawnpoint1.position : new Vector3(),
            Quaternion.identity );
        PlayerBodySpawner playerABodySpawner = playerA.GetComponent<PlayerBodySpawner>();
        playerABodySpawner.m_model = m_playerModelA;
        playerABodySpawner.SpawnBody();
        PlayerBodyRefs playerABodyRefs = playerA.GetComponentInChildren<PlayerBodyRefs>();

        GameObject playerB = Instantiate( m_playerPrefab, spawnpoint2 ? spawnpoint2.position : new Vector3(),
            Quaternion.identity );
        PlayerBodySpawner playerBBodySpawner = playerB.GetComponent<PlayerBodySpawner>();
        playerBBodySpawner.m_model = m_playerModelB;
        playerBBodySpawner.SpawnBody();
        PlayerBodyRefs playerBBodyRefs = playerB.GetComponentInChildren<PlayerBodyRefs>();

        activePlayer = playerA.GetComponent<PlayerClass>();
        inactivePlayer = playerB.GetComponent<PlayerClass>();

        activePlayer.input = activePlayer.gameObject.AddComponent<PlayerInputClass>();
        inactivePlayer.input = inactivePlayer.gameObject.AddComponent<PlayerInputClass>();

        activePlayer.cameraPosition = playerABodyRefs.m_cameraPosition.transform;
        activePlayer.playerModel = playerABodyRefs.m_body.transform;
        activePlayer.playerColl = playerABodyRefs.m_body.GetComponent<CapsuleCollider>();
        activePlayer.backPackPos = playerABodyRefs.m_backPack.transform;
        activePlayer.animator = playerABodyRefs.m_animator;
        activePlayer.viewModelAnimator = playerABodyRefs.m_viewModelAnimator;
        activePlayer.modelHead = playerABodyRefs.m_modelHead;
        activePlayer.modelNeck = playerABodyRefs.m_modelNeck;
        activePlayer.otherPlayer = inactivePlayer;

        inactivePlayer.cameraPosition = playerBBodyRefs.m_cameraPosition.transform;
        inactivePlayer.playerModel = playerBBodyRefs.m_body.transform;
        inactivePlayer.playerColl = playerBBodyRefs.m_body.GetComponent<CapsuleCollider>();
        inactivePlayer.backPackPos = playerBBodyRefs.m_backPack.transform;
        inactivePlayer.animator = playerBBodyRefs.m_animator;
        inactivePlayer.viewModelAnimator = playerBBodyRefs.m_viewModelAnimator;
        inactivePlayer.modelHead = playerBBodyRefs.m_modelHead;
        inactivePlayer.modelNeck = playerBBodyRefs.m_modelNeck;
        inactivePlayer.otherPlayer = activePlayer;

        activePlayer.SetupGrab();
        inactivePlayer.SetupGrab();

        activePlayer.backPack = playerA.GetComponent<PlayerBackpack>();
        inactivePlayer.backPack = playerB.GetComponent<PlayerBackpack>();

        activePlayer.bodyRenderer = playerABodyRefs.m_renderer;
        activePlayer.viewModel = playerABodyRefs.m_viewModel;
        inactivePlayer.bodyRenderer = playerBBodyRefs.m_renderer;
        inactivePlayer.viewModel = playerBBodyRefs.m_viewModel;

        inactivePlayer.setActive( false );
        activePlayer.setActive( true );
        activePlayer.input.BindPlayerInput();

        playerCamera.cameraPosition = activePlayer.cameraPosition;
        playerCamera.playerRotation = activePlayer.playerModel;

        bothPlayersActive = true;
        AttachInstant( activePlayer );
        studioListener.AttenuationObject = activePlayer.gameObject;
    }

    public void ResetPlayers()
    {
        if( activePlayer )
            activePlayer.ResetPlayer( spawnpoint1 );
        if( inactivePlayer )
            inactivePlayer.ResetPlayer( spawnpoint2 );
    }

    public void SetSpawnpoints( Transform _spawnpoint1, Transform _spawnpoint2 )
    {
        spawnpoint1 = _spawnpoint1;
        spawnpoint2 = _spawnpoint2;
    }

    private void AttachInstant( PlayerClass player )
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
        if( inactivePlayer == null || isCameraTransitioning || !inactivePlayer.thisPlayerSwitchable )
            return;
        PlayerClass previousActive = activePlayer;

        previousActive.setActive( false );
        activePlayer = inactivePlayer;
        inactivePlayer = previousActive;
        activePlayer.input.BindPlayerInput();
        activePlayer.movement.cameraHeight = inactivePlayer.movement.cameraHeight;

        StartCoroutine( SwapCamera( previousActive, activePlayer ) );
    }

    IEnumerator SwapCamera( PlayerClass from, PlayerClass to )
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
        playerCamera.prevY = startPitch;
        playerCamera.prevX = startYaw;
        playerCamera.cameraPosition = toPos;
        to.setActive( true );
        isCameraTransitioning = false;
        studioListener.AttenuationObject = to.gameObject;
        OnPlayerSwap.Invoke( to );
    }
}