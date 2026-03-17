using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerMovement : MonoBehaviour
{
    public bool isActivePlayer = false;
    [InlineEditor]
    public PlayerSettings settings;
    [ Header( "Movement Variables" ) ]
    [ SerializeField ]
    private float moveSpeed;

    [ SerializeField ]
    private float acceleration;
    
    [ SerializeField ]
    private float sprintSpeed;

    [ SerializeField ]
    private float jumpForce;

    private Vector3 inputDir;

    [ Header( "Dependencies" ) ]
    [ SerializeField ]
    private Rigidbody rb;

    [ SerializeField ]
    public Transform playerModel;
    
    [ SerializeField ]
    public Transform cameraPosition;

    [ SerializeField ]
    private PlayerInput playerInput;

    public bool sprinting;
    private float tempSpeed;
    public bool jumped;
    public bool grounded;
        

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable()
    {
        playerInput.enabled = false;
        tempSpeed = moveSpeed;
    }

    void Start()
    {
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 moveDir = playerModel.transform.right * inputDir.x + playerModel.transform.forward * inputDir.z;
        moveDir.y = 0.0f;

        grounded = groundCheck();
        
        if( sprinting )
        {
            tempSpeed = sprintSpeed;
        }
        else
        {
            tempSpeed = moveSpeed;
        }
        
        if( jumped && grounded )
        {
            Vector3 jumpVec = new Vector3( 0.0f, jumpForce, 0.0f );
            rb.AddForce( jumpVec );
        }
        
        moveDir = moveDir.normalized * tempSpeed;
        float maxAcceleration = acceleration * Time.fixedDeltaTime;
        Vector3 accelerationVec = Vector3.ClampMagnitude( moveDir - rb.linearVelocity, maxAcceleration );
        rb.linearVelocity += new Vector3(accelerationVec.x, 0.0f, accelerationVec.z);
    }

    private bool groundCheck()
    {
        Ray ray = new Ray( playerModel.transform.position, Vector3.down );
        return Physics.Raycast( ray, 1.01f );
    }

    public void setActive( bool active )
    {
        isActivePlayer = active;
        playerInput.enabled = active;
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