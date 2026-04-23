using System;
using FMOD.Studio;
using Sirenix.OdinInspector;
using Tooling.DevConsole;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMovement : MonoBehaviour //THIS CLASS IS HELLSPAWN
{
    private static readonly int Moving = Animator.StringToHash( "Moving" );
    private static readonly int InAir = Animator.StringToHash( "InAir" );
    private static readonly int Jump = Animator.StringToHash( "Jump" );
    private static readonly int Animkill = Animator.StringToHash( "animkill" );
    private static readonly int MovingForth = Animator.StringToHash( "MovingForth" );
    private static readonly int MovingBack = Animator.StringToHash( "MovingBack" );
    private static readonly int MovingLeft = Animator.StringToHash( "MovingLeft" );
    private static readonly int MovingRight = Animator.StringToHash( "MovingRight" );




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

    [ SerializeField ]
    private float airControlClampValue;

    [ ReadOnly ]
    public Vector3 moveDir;

    [ Header( "Dependencies" ) ]
    public float cameraHeight;

    public float colliderHeight;
    public float colliderCenterHeight;

    [ Header( "Debug" ) ]
    [ ReadOnly ]
    public bool grounded;

    private float tempSpeed;

    [ ReadOnly ]
    public bool onPlatform;

    [ ReadOnly ]
    public Vector3 gravityDir;

    [ ReadOnly ]
    public RaycastHit groundedHit;

    [ ReadOnly ]
    private LayerMask heldObjectLayer;

    [ ReadOnly ]
    public Animator animator;
    [ ReadOnly ]
    public Animator viewModelAnimator;
    
    private bool groundedLastFrame;
    private bool currentlyCrouched;
    private bool crouchLastFrame;
    private bool animkill;

    private GameObject platform;

    private Vector3 groundNormal;
    private Vector3 platformLastPos;
    private Vector3 platformVel;

    private Rigidbody rb;

    private AnimState currentState;

    private enum AnimState
    {
        Forward,
        Backward,
        Left,
        Right,
        None
    }


    private void OnEnable()
    {
        tempSpeed = moveSpeed;
        heldObjectLayer = LayerMask.GetMask( "HeldObject", "Ignore Raycast" );
        platformLastPos = Vector3.zero;
        gravityDir = Vector3.down;
        animkill = false;
    }

    public void Initialize( Rigidbody _rb )
    {
        rb = _rb;
    }

    public void MovementUpdate( ref PlayerInputClass.Inputs inputs )
    {
        grounded = groundCheck();
        animator.SetBool( InAir, !grounded );
        viewModelAnimator.SetBool( InAir, !grounded );

        moveDir = transform.right * inputs.InputDir.x + transform.forward * inputs.InputDir.y;
        moveDir.y = 0.0f;


        if( grounded && (Mathf.Abs( rb.linearVelocity.x ) > 0.0f || Mathf.Abs( rb.linearVelocity.z ) > 0.0f) &&
            inputs.InputDir.magnitude > 0.0f )
        {
            if( inputs.InputDir.y > 0 ) 
                currentState = AnimState.Forward;
            else if(inputs.InputDir.y < 0)
                currentState = AnimState.Backward;
            else if( inputs.InputDir.x > 0 )
                currentState = AnimState.Left;
            else if( inputs.InputDir.x < 0 )
                currentState = AnimState.Right;
        }
        else 
            currentState = AnimState.None;
        
        SetAnimationState();
        
        TryCrouch(inputs.Crouch);
        
        if( inputs.Jump )
        {
            inputs.Jump = false;
            TryJump();
        }

        if( grounded )
        {
            rb.useGravity = false;
            groundMove();
        }
        else
        {
            rb.useGravity = true;
            animator.SetBool( InAir, true );
            viewModelAnimator.SetBool( InAir, true );
            airMove();
        }

        if( onPlatform && grounded )
            moveOnPlatform();

        if( grounded && !groundedLastFrame )
            AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_playerLand, groundedHit.point );

        groundedLastFrame = grounded;
    }

    private void airMove()
    {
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
            if( hit.collider.CompareTag( "Slidey" ) ) 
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
        Ray ray = new Ray( transform.position - new Vector3( 0, 0.25f, 0 ), -gravityDir );
        if( Physics.SphereCast( ray, 0.4f, out var _, 0.75f ) )
        {
            tempSpeed = crouchSpeed;
            return false;
        }

        return true;
    }

    private void SetAnimationState() //i cant believe jesus died for this
    {
        switch( currentState )
        {
            case AnimState.None:viewModelAnimator.SetBool( MovingForth, false );
                viewModelAnimator.SetBool( MovingBack,false );
                viewModelAnimator.SetBool( MovingLeft,false );
                viewModelAnimator.SetBool( MovingRight,false );
                animator.SetBool( Moving, false );
                break;
            case AnimState.Forward: viewModelAnimator.SetBool( MovingForth, true );
                viewModelAnimator.SetBool( MovingBack,false );
                viewModelAnimator.SetBool( MovingLeft,false );
                viewModelAnimator.SetBool( MovingRight,false );
                animator.SetBool( Moving, true );
                break;
            case AnimState.Backward: viewModelAnimator.SetBool( MovingForth, false );
                viewModelAnimator.SetBool( MovingBack,true );
                viewModelAnimator.SetBool( MovingLeft,false );
                viewModelAnimator.SetBool( MovingRight,false );
                animator.SetBool( Moving, true );
                break;
            case AnimState.Left: viewModelAnimator.SetBool( MovingForth, false );
                viewModelAnimator.SetBool( MovingBack,false );
                viewModelAnimator.SetBool( MovingLeft,true );
                viewModelAnimator.SetBool( MovingRight,false );
                animator.SetBool( Moving, true );
                break;
            case AnimState.Right: viewModelAnimator.SetBool( MovingForth, false );
                viewModelAnimator.SetBool( MovingBack,false );
                viewModelAnimator.SetBool( MovingLeft,false );
                viewModelAnimator.SetBool( MovingRight,true );
                animator.SetBool( Moving, true );
                break;
        }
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

    private void TryCrouch( bool crouch )
    {
        if( crouch )
        {
            tempSpeed = crouchSpeed;
            colliderHeight = 1.22f;
            colliderCenterHeight = 0.61f;
            cameraHeight = 0;
            currentlyCrouched = true;
        }
        else if( headCheck() )
        {
            tempSpeed = moveSpeed;
            colliderHeight = 1.625f;
            colliderCenterHeight = 0.8125f;
            cameraHeight = 0.5f;
            currentlyCrouched = false;
        }

        crouchLastFrame = currentlyCrouched;
    }

    private void TryJump()
    {
        if( !grounded )
            return;
        if( onPlatform )
            rb.linearVelocity = new Vector3( rb.linearVelocity.x + platformVel.x, platformVel.y,
                rb.linearVelocity.z + platformVel.z );
        else
            rb.linearVelocity = new Vector3( rb.linearVelocity.x, 0.0f, rb.linearVelocity.z );

        Vector3 jumpVec = new Vector3( 0.0f, jumpForce * -gravityDir.y, 0.0f );
        rb.AddForce( jumpVec );
        animator.SetBool( Jump, true );
        viewModelAnimator.SetBool( Jump, true );

        AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_playerJump, groundedHit.point );
    }

    [ ConsoleCommand( "tAnim", "toggles animations", requiresTarget: true ) ]
    public void funnyAnimationKillHAHA()
    {
        animkill = !animkill;
        animator.SetBool( Animkill, animkill );
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere( groundedHit.point, 0.4f );
    }
}