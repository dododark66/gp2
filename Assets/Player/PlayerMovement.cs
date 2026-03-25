using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerMovement : MonoBehaviour
{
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
    private float sprintSpeed;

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
    public bool sprinting;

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
    [ReadOnly]
    public PlayerGrab grab;

    [ ReadOnly ]
    public Transform backPackPos;

    [ ReadOnly ]
    public PlayerBackpack backPack;

    [ ReadOnly ]
    public AugmentBase currentEquipped;
    
    [ReadOnly]
    public bool thisPlayerSwitchable;

    public bool onPlatform;
    public bool crouch;
    
    private LayerMask layerMask;
    private RaycastHit groundedHit;
    private GameObject platform;
    private Vector3 groundNormal;
    private Vector3 platformLastPos;
    private Vector3 platformVel;
    private bool activateAugment;
    private void OnEnable()
    {
        tempSpeed = moveSpeed;
        layerMask = LayerMask.GetMask("HeldObject");
        platformLastPos = Vector3.zero;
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
            return;
        }
        grounded = groundCheck();

        if( attach )
        {
            if( grab.isHolding)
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

        if( activateAugment )
        {
            if( currentEquipped )
            {
                activateAugment = false;
                currentEquipped.Toggle();
            }
        }

        if( detach )
        {
            if( backPack.occupied )
            {
                detach = false;
                backPack.Deploy( (playerModel.transform.forward * forwardForce) + (playerModel.transform.up *  upwardsForce) );
            }
        }

        if( jumped && grounded )
        {
            if( onPlatform )
            {
                rb.linearVelocity = new Vector3( rb.linearVelocity.x + platformVel.x, 0.0f, rb.linearVelocity.z + platformVel.z );
            }
            else
            {
                rb.linearVelocity = new Vector3( rb.linearVelocity.x, 0.0f, rb.linearVelocity.z );
            }
            Vector3 jumpVec = new Vector3( 0.0f, jumpForce, 0.0f );
            rb.AddForce( jumpVec );
            jumped = false;
        }

        if( crouch )
        {
            playerColl.height = 1.5f;
            playerColl.center = new Vector3( playerColl.center.x, -0.25f, playerColl.center.z );
            cameraPosition.localPosition =
                new Vector3( cameraPosition.localPosition.x, 0.0f, cameraPosition.localPosition.z );
        }
        else if(!crouch && headCheck())
        {
            playerColl.height = 2f;
            playerColl.center = new Vector3( playerColl.center.x, 0f, playerColl.center.z );
            cameraPosition.localPosition =
                new Vector3( cameraPosition.localPosition.x, 0.5f, cameraPosition.localPosition.z );
        }
        
        if( grounded )
        {
            rb.useGravity = false;
            groundMove();
        }
        else
        {
            rb.useGravity = true;
            airMove();
        }
        if( onPlatform && grounded )
        {
            moveOnPlatform();
        }
        
        transform.rotation = playerModel.rotation;
    }

    private void airMove()
    {
        Vector3 moveDir = playerModel.transform.right * inputDir.x + playerModel.transform.forward * inputDir.z;
        
        moveDir.y = 0.0f;
        
        if( rb.linearVelocity.magnitude < airControlClampValue )
        {
            float maxAccel = airAcceleration * Time.fixedDeltaTime;
            moveDir = moveDir.normalized * moveSpeed;
            Vector3 desired = Vector3.ProjectOnPlane( moveDir - rb.linearVelocity, Vector3.up );
            Vector3 accelVec = Vector3.ClampMagnitude( desired, maxAccel );
            rb.linearVelocity += new Vector3( accelVec.x, 0.0f, accelVec.z );
        }
        
    }

    private void groundMove()
    {
        Vector3 moveDir = playerModel.transform.right * inputDir.x + playerModel.transform.forward * inputDir.z;
        
        moveDir.y = 0.0f; 
        
        if( sprinting )
        {
            tempSpeed = sprintSpeed;
        }
        else
        {
            tempSpeed = moveSpeed;
        }
        
        moveDir = Vector3.ProjectOnPlane(moveDir, groundNormal).normalized * tempSpeed;
        float maxAcceleration = acceleration * Time.fixedDeltaTime;
        Vector3 accelerationVec = Vector3.ClampMagnitude( moveDir - rb.linearVelocity, maxAcceleration );
        rb.linearVelocity += accelerationVec;
    }

    private bool groundCheck()
    {
        Ray ray = new Ray( playerModel.transform.position, Vector3.down );
        
        if( Physics.SphereCast( ray, 0.4f, out var hit, 0.5f, ~layerMask ) )
        {
            groundNormal = hit.normal;
            groundedHit = hit;
            if( Vector3.Dot( groundNormal, Vector3.up ) < 0.5f )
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
        Ray ray = new Ray( playerModel.transform.position, Vector3.up );
        if( Physics.SphereCast( ray, 0.4f, out var hit, 0.5f ) )
        {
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
        if(!active)
        {
            other.inputDir = inputDir;
            other.crouch = crouch;
            UnbindPlayerInput();
            inputDir = Vector3.zero;
            playerModel.transform.localRotation = Quaternion.identity;
            crouch = false;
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

        m_input.actions[ "Sprint" ].performed += onSprint;
        m_input.actions[ "Sprint" ].canceled += onSprint;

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
        
        m_input.actions[ "Sprint" ].performed -= onSprint;
        m_input.actions[ "Sprint" ].canceled -= onSprint;
        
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

    public void onSprint( InputAction.CallbackContext ctx )
    {
        sprinting = ctx.ReadValueAsButton();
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

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere( groundedHit.point, 0.4f );
    }
}