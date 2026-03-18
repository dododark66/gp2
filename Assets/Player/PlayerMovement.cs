using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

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

    private Vector3 inputDir;

    [ Header( "Dependencies" ) ]
    [ SerializeField ]
    private Rigidbody rb;

    public Transform playerModel;

    public Transform cameraPosition;

    public Collider playerColl;

    [ Header( "Debug" ) ]
    [ ReadOnly ]
    public bool sprinting;

    [ ReadOnly ]
    public bool jumped;

    [ ReadOnly ]
    public bool grounded;

    private float tempSpeed;

    private PlayerGrab grab;

    private void OnEnable()
    {
        tempSpeed = moveSpeed;
    }

    public void CONNECT()
    {
        grab = GetComponent<PlayerGrab>();
        grab.cameraPosition = cameraPosition;
        grab.playerColl = playerColl;
    }

    void FixedUpdate()
    {
        
        grounded = groundCheck();

       

        if( jumped && grounded )
        {
            Vector3 jumpVec = new Vector3( 0.0f, jumpForce, 0.0f );
            rb.AddForce( jumpVec );
            jumped = false;
        }

        if( grounded )
        {
            groundMove();
        }
        else
        {
            airMove();
        }

       
    }

    private void airMove()
    {
        Vector3 moveDir = playerModel.transform.right * inputDir.x + playerModel.transform.forward * inputDir.z;
        moveDir.y = 0.0f;
        
        if( rb.linearVelocity.magnitude < 20 )
        {
            float maxAccel = airAcceleration * Time.fixedDeltaTime;
            moveDir = moveDir.normalized * 10;
            Vector3 accelVec = Vector3.ClampMagnitude( moveDir - rb.linearVelocity, maxAccel );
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
        
        moveDir = moveDir.normalized * tempSpeed;
        float maxAcceleration = acceleration * Time.fixedDeltaTime;
        Vector3 accelerationVec = Vector3.ClampMagnitude( moveDir - rb.linearVelocity, maxAcceleration );
        rb.linearVelocity += new Vector3( accelerationVec.x, 0.0f, accelerationVec.z );
    }

    private bool groundCheck()
    {
        Ray ray = new Ray( playerModel.transform.position, Vector3.down );
        return Physics.Raycast( ray, 1.0f );
    }

    public void setActive( bool active )
    {
        isActivePlayer = active;
        if( active )
        {
            BindPlayerInput( PlayerInputHolder.Instance.m_input );
        }
        else
        {
            UnbindPlayerInput();
            inputDir = Vector3.zero;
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
        
        grab.BindPlayerInput( m_input );

    }

    public void UnbindPlayerInput()
    {
        if( m_input == null )
        {
            return;
        }

        m_input.actions[ "Move" ].performed -= onMove;
        m_input.actions[ "Move" ].canceled -= onMove;

        m_input.actions[ "Jump" ].performed -= onJump;
        m_input.actions[ "Jump" ].canceled -= onJump;
        
        m_input.actions[ "Sprint" ].performed -= onSprint;
        m_input.actions[ "Sprint" ].canceled -= onSprint;
        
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
}