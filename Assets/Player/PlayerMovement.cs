using FMOD.Studio;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour //THIS CLASS IS HELLSPAWN
{
    private static readonly int Moving = Animator.StringToHash( "Moving" );
    private static readonly int InAir = Animator.StringToHash( "InAir" );
    private static readonly int Jump = Animator.StringToHash( "Jump" );
    private static readonly int Animkill = Animator.StringToHash( "animkill" );
    public bool isActivePlayer = false;

    [ InlineEditor ]
    public PlayerSettings settings;

    [ Header( "Movement Variables" ) ]
    [ SerializeField ]
    private float moveSpeed;

    [ SerializeField ]
    private float acceleration;

    [ SerializeField ]
    private float airAcceleration;

    [ SerializeField ]
    private float crouchSpeed;

    [ SerializeField ]
    private float jumpForce;

    [ Header( "Deployment Settings" ) ]
    [ SerializeField ]
    private float forwardForce = 15;

    [ SerializeField ]
    private float upwardsForce = 30;

    [ SerializeField ]
    private float airControlClampValue;

    private Vector3 inputDir;

    [ Header( "Dependencies" ) ]
    [ SerializeField ]
    public Rigidbody rb;

    public Transform playerModel;

    public Transform cameraPosition;

    public CapsuleCollider playerColl;

    public Collider conductorColl;

    [ Header( "Debug" ) ]
    [ ReadOnly ]
    public bool crouch;

    [ ReadOnly ]
    public bool jumped;

    [ ReadOnly ]
    public bool attach;

    [ ReadOnly ]
    public bool detach;

    [ ReadOnly ]
    public bool grounded;

    [ ReadOnly ]
    public PlayerMovement other;

    private float tempSpeed;

    [ ReadOnly ]
    public PlayerGrab grab;

    [ ReadOnly ]
    public Transform backPackPos;

    [ ReadOnly ]
    public PlayerBackpack backPack;

    [ ReadOnly ]
    public AugmentBase currentEquipped;

    [ ReadOnly ]
    public bool thisPlayerSwitchable;

    [ ReadOnly ]
    public bool onPlatform;

    [ ReadOnly ]
    public bool dropped;

    [ ReadOnly ]
    public bool isFlipped;

    [ ReadOnly ]
    public Vector3 gravityDir;

    [ ReadOnly ]
    public RaycastHit groundedHit;

    [ ReadOnly ]
    private LayerMask heldObjectLayer;

    [ ReadOnly ]
    public Animator animator;

    [ ReadOnly ]
    public float camrotangle;

    private bool groundedLastFrame;
    private bool activateAugment;
    private bool currentlyCrouched;
    private bool flipping;
    private bool crouchLastFrame;
    private bool animkill;

    private GameObject platform;

    private Vector3 groundNormal;
    private Vector3 platformLastPos;
    private Vector3 platformVel;

    private Quaternion startFlipRot;
    private Quaternion targetFlipRot;

    private float fliptimer;
    private float targetAngle;

    [ HideInInspector ]
    public SkinnedMeshRenderer bodyRenderer;

    private EventInstance footstepInstance;

    private void Start()
    {
        footstepInstance = AudioManager.Instance.CreateEventInstance( FMODEvents.Instance.m_playerFootsteps );
    }

    private void OnEnable()
    {
        tempSpeed = moveSpeed;
        heldObjectLayer = LayerMask.GetMask( "HeldObject", "Ignore Raycast" );
        platformLastPos = Vector3.zero;
        gravityDir = Vector3.down;
        animkill = false;
    }

    public void SetupGrab()
    {
        grab = GetComponent<PlayerGrab>();
        grab.cameraPosition = cameraPosition;
        grab.playerColl = playerColl;
        thisPlayerSwitchable = true;
    }

    void FixedUpdate()
    {
        if( !thisPlayerSwitchable )
        {
            UpdateSound();
            return;
        }

        grounded = groundCheck();
        animator.SetBool( InAir, !grounded );

        if( (Mathf.Abs( rb.linearVelocity.x ) > 0.0f || Mathf.Abs( rb.linearVelocity.z ) > 0.0f) &&
            inputDir.magnitude > 0.0f )
        {
            animator.SetBool( Moving, true );
        }
        else
        {
            animator.SetBool( Moving, false );
        }

        if( flipping )
        {
            fliptimer += Time.deltaTime;
            float t = fliptimer / 0.5f;
            t = Mathf.Clamp01( t );
            transform.rotation = Quaternion.Slerp( startFlipRot, targetFlipRot, t );
            camrotangle = Mathf.Lerp( camrotangle, targetAngle, t );
            if( t >= 1 )
            {
                flipping = false;
                transform.rotation = targetFlipRot;
                fliptimer = 0.0f;
            }
        }

        if( attach )
            TryAttach();

        if( activateAugment )
            TryActivate();

        if( detach )
            TryDetach();

        TryCrouch();

        if( grounded )
        {
            rb.useGravity = false;
            groundMove();
        }
        else
        {
            rb.useGravity = true;
            animator.SetBool( InAir, true );
            airMove();
        }

        if( onPlatform && grounded )
        {
            moveOnPlatform();
        }

        UpdateSound();

        if( grounded && !groundedLastFrame )
        {
            AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_playerLand, groundedHit.point );
        }

        groundedLastFrame = grounded;
    }

    private void airMove()
    {
        Vector3 moveDir = playerModel.transform.right * inputDir.x + playerModel.transform.forward * inputDir.z;

        moveDir.y = 0.0f;

        if( rb.linearVelocity.magnitude < airControlClampValue )
        {
            float maxAccel = airAcceleration * Time.fixedDeltaTime;
            moveDir = moveDir.normalized * tempSpeed;
            Vector3 desired = Vector3.ProjectOnPlane( moveDir - rb.linearVelocity, Vector3.up );
            Vector3 accelVec = Vector3.ClampMagnitude( desired, maxAccel );
            rb.linearVelocity += new Vector3( accelVec.x, 0.0f, accelVec.z );
        }
    }

    private void groundMove()
    {
        Vector3 moveDir = playerModel.transform.right * inputDir.x + playerModel.transform.forward * inputDir.z;

        moveDir.y = 0.0f;

        if( jumped )
        {
            jumped = false;
            if( onPlatform )
            {
                rb.linearVelocity = new Vector3( rb.linearVelocity.x + platformVel.x, 0.0f,
                    rb.linearVelocity.z + platformVel.z );
            }
            else
            {
                rb.linearVelocity = new Vector3( rb.linearVelocity.x, 0.0f, rb.linearVelocity.z );
            }

            Vector3 jumpVec = new Vector3( 0.0f, jumpForce * -gravityDir.y, 0.0f );
            rb.AddForce( jumpVec );
            animator.SetBool( Jump, true );

            AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_playerJump, groundedHit.point );
            jumped = false;
        }

        moveDir = Vector3.ProjectOnPlane( moveDir, groundNormal ).normalized * tempSpeed;
        float maxAcceleration = acceleration * Time.fixedDeltaTime;
        Vector3 accelerationVec = Vector3.ClampMagnitude( moveDir - rb.linearVelocity, maxAcceleration );
        rb.linearVelocity += accelerationVec;
    }

    private bool groundCheck()
    {
        Ray ray = new Ray( transform.position, gravityDir );

        if( Physics.SphereCast( ray, 0.4f, out var hit, 0.7f, ~heldObjectLayer ) )
        {
            groundNormal = hit.normal;
            groundedHit = hit;
            if( Vector3.Dot( groundNormal, -gravityDir ) < 0.5f )
                return false;
            if( hit.collider.CompareTag( "Platform" ) )
            {
                platform = hit.transform.gameObject;
                onPlatform = true;
            }
            else
            {
                platform = null;
                platformLastPos = Vector3.zero;
                onPlatform = false;
            }

            return true;
        }

        platform = null;
        platformLastPos = Vector3.zero;
        onPlatform = false;
        return false;
    }

    private bool headCheck()
    {
        Ray ray = new Ray( cameraPosition.position - new Vector3( 0, 0.5f, 0 ), -gravityDir );
        if( Physics.SphereCast( ray, 0.4f, out var _, 0.75f ) )
        {
            tempSpeed = crouchSpeed;
            return false;
        }

        return true;
    }

    private void moveOnPlatform()
    {
        if( platformLastPos == Vector3.zero )
            platformLastPos = platform.transform.position;
        Vector3 platformDelta = platform.transform.position - platformLastPos;
        platformVel = platformDelta / Time.fixedDeltaTime;
        platformLastPos = platform.transform.position;

        rb.MovePosition( rb.position + platformDelta );
    }

    public void setActive( bool active )
    {
        isActivePlayer = active;
        bodyRenderer.enabled = !active;
        if( !active )
        {
            other.inputDir = inputDir;
            other.crouch = crouch;
            UnbindPlayerInput();
            inputDir = Vector3.zero;
            playerModel.transform.localRotation = Quaternion.identity;
            crouch = false;
        }
    }

    public void SetPlayerFlip( Quaternion startRot, Quaternion targetRot )
    {
        startFlipRot = startRot;
        targetFlipRot = targetRot;
        targetAngle = 0;
        flipping = true;
    }

    public void TryFlip( Vector3 toDir, float target )
    {
        if( flipping )
            return;
        startFlipRot = transform.rotation;
        Vector3 curForward = transform.forward;
        targetFlipRot = Quaternion.LookRotation( curForward, -toDir );
        gravityDir = toDir;
        targetAngle = target;
        flipping = true;
    }

    private void TryAttach()
    {
        if( grab.isHolding )
        {
            attach = false;
            backPack.tryInsert( grab.grabbedObject );
        }
        else if( !grab.isHolding && backPack.occupied )
        {
            attach = false;
            backPack.DropToHands();
        }
    }

    private void TryActivate()
    {
        if( currentEquipped )
        {
            activateAugment = false;
            currentEquipped.Toggle();
        }
    }

    private void TryDetach()
    {
        if( backPack.occupied )
        {
            detach = false;
            backPack.Deploy( (playerModel.transform.forward * forwardForce) +
                             (playerModel.transform.up * upwardsForce) );
        }
    }

    private void TryCrouch()
    {
        if( crouchLastFrame == crouch )
            return;

        if( crouch )
        {
            tempSpeed = crouchSpeed;
            playerColl.height = 1.22f;
            playerColl.center = new Vector3( playerColl.center.x, 0.61f, playerColl.center.z );
            cameraPosition.localPosition =
                new Vector3( cameraPosition.localPosition.x, 0.0f, cameraPosition.localPosition.z );
            currentlyCrouched = true;
        }
        else if( headCheck() )
        {
            tempSpeed = moveSpeed;
            playerColl.height = 1.625f;
            playerColl.center = new Vector3( playerColl.center.x, 0.8125f, playerColl.center.z );
            cameraPosition.localPosition =
                new Vector3( cameraPosition.localPosition.x, 0.5f, cameraPosition.localPosition.z );
            currentlyCrouched = false;
        }

        crouchLastFrame = currentlyCrouched;
    }

    public void funnyAnimationKillHAHA()
    {
        animkill = !animkill;
        animator.SetBool( Animkill, animkill );
    }

    private void UpdateSound()
    {
        if( isActivePlayer && grounded && rb.linearVelocity.magnitude > 0f )
        {
            footstepInstance.getPlaybackState( out PLAYBACK_STATE playbackState );
            if( playbackState == PLAYBACK_STATE.STOPPED )
            {
                footstepInstance.start();
            }
        }
        else
        {
            footstepInstance.stop( STOP_MODE.ALLOWFADEOUT );
        }
    }

    private PlayerInput m_input;

    public void BindPlayerInput( PlayerInput _playerInput )
    {
        m_input = _playerInput;
        m_input.actions[ "Move" ].performed += onMove;
        m_input.actions[ "Move" ].canceled += onMove;

        m_input.actions[ "Jump" ].performed += onJump;
        m_input.actions[ "Jump" ].canceled += onJump;

        m_input.actions[ "Attach" ].performed += onAttach;
        m_input.actions[ "Attach" ].canceled += onAttach;

        m_input.actions[ "Deploy" ].performed += onDeploy;
        m_input.actions[ "Deploy" ].canceled += onDeploy;

        m_input.actions[ "Activate" ].performed += onActivate;
        m_input.actions[ "Activate" ].canceled += onActivate;

        m_input.actions[ "Crouch" ].performed += onCrouch;
        m_input.actions[ "Crouch" ].canceled += onCrouch;

        grab.BindPlayerInput( m_input );
    }

    public void UnbindPlayerInput()
    {
        if( m_input is null )
        {
            return;
        }

        m_input.actions[ "Move" ].performed -= onMove;
        m_input.actions[ "Move" ].canceled -= onMove;

        m_input.actions[ "Jump" ].performed -= onJump;
        m_input.actions[ "Jump" ].canceled -= onJump;

        m_input.actions[ "Attach" ].performed -= onAttach;
        m_input.actions[ "Attach" ].canceled -= onAttach;

        m_input.actions[ "Deploy" ].performed -= onDeploy;
        m_input.actions[ "Deploy" ].canceled -= onDeploy;

        m_input.actions[ "Activate" ].performed -= onActivate;
        m_input.actions[ "Activate" ].canceled -= onActivate;

        m_input.actions[ "Crouch" ].performed -= onCrouch;
        m_input.actions[ "Crouch" ].canceled -= onCrouch;


        grab.UnbindPlayerInput();
    }

    public void onMove( InputAction.CallbackContext ctx )
    {
        inputDir = new Vector3( ctx.ReadValue<Vector2>().x, 0.0f, ctx.ReadValue<Vector2>().y );
    }

    public void onJump( InputAction.CallbackContext ctx )
    {
        jumped = ctx.ReadValueAsButton();
    }

    public void onAttach( InputAction.CallbackContext ctx )
    {
        attach = ctx.ReadValueAsButton();
    }

    public void onDeploy( InputAction.CallbackContext ctx )
    {
        detach = ctx.ReadValueAsButton();
    }

    public void onActivate( InputAction.CallbackContext ctx )
    {
        activateAugment = ctx.ReadValueAsButton();
    }

    public void onCrouch( InputAction.CallbackContext ctx )
    {
        crouch = ctx.ReadValueAsButton();
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere( groundedHit.point, 0.4f );
    }
}