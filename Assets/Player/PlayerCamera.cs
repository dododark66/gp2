using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class PlayerCamera : MonoBehaviour
{
    [ Header( "Camera Variables" ) ]
    [ FormerlySerializedAs( "YMinValue" ) ]
    [ SerializeField ]
    private float yMinValue;

    [ FormerlySerializedAs( "YMaxValue" ) ]
    [ SerializeField ]
    private float yMaxValue;

    [ FormerlySerializedAs( "Sensitivity" ) ]
    [ SerializeField ]
    private float sensitivity;

    [ Header( "Dependencies" ) ]
    public Transform cameraPosition;

    public Transform playerRotation;
    public PairManager pairManager;

    private Vector2 lookDir;

    [ Header( "Debug" ) ]
    [ ReadOnly ]
    public float currentX;

    [ ReadOnly ]
    public float currentY;

    private Camera mainCamera;


    void Start()
    {
        mainCamera = Camera.main;

        if( SceneManager.GetActiveScene().name != "MainScene" )
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    void LateUpdate()
    {
        PlayerMovement active = pairManager.activePlayer;

        if( !active || !active.isActivePlayer )
        {
            return;
        }

        if( active.isFlipped )
        {
            currentX -= lookDir.x * sensitivity;
            currentY += lookDir.y * sensitivity;
        }
        else
        {
            currentX += lookDir.x * sensitivity;
            currentY -= lookDir.y * sensitivity;
        }
        

        currentY = Mathf.Clamp( currentY, yMinValue, yMaxValue );


        mainCamera.transform.position = cameraPosition.position;

        
        
        Quaternion playerRot = Quaternion.Euler( 0.0f, currentX, active.camrotangle );
        active.transform.rotation = playerRot;
        Quaternion rotation = Quaternion.Euler( currentY, currentX, active.camrotangle );
        mainCamera.transform.rotation = rotation;
        cameraPosition.rotation = rotation;

        
    }

    private PlayerInput m_input;

    public void BindPlayerInput( PlayerInput _playerInput )
    {
        m_input = _playerInput;
        m_input.actions[ "Look" ].performed += onLook;
        m_input.actions[ "Look" ].canceled += onLook;
    }

    public void UnbindPlayerInput()
    {
        if( m_input is null )
        {
            return;
        }

        m_input.actions[ "Look" ].performed -= onLook;
        m_input.actions[ "Look" ].canceled -= onLook;
    }

    public void onLook( InputAction.CallbackContext ctx )
    {
        lookDir = ctx.ReadValue<Vector2>();
    }
}