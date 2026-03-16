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
    private float maxSpeed;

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
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable()
    {
        playerInput.enabled = false;
    }

    void Start()
    {
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 moveDir = playerModel.transform.right * inputDir.x + playerModel.transform.forward * inputDir.z;

        moveDir.x = Mathf.Clamp( moveDir.x, -maxSpeed, maxSpeed );
        moveDir.z = Mathf.Clamp( moveDir.z, -maxSpeed, maxSpeed );
        moveDir.y = 0.0f;

        rb.AddForce( moveDir * moveSpeed );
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
}