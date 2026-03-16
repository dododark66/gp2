using UnityEngine;
using UnityEngine.InputSystem;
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
    [ SerializeField ]
    public Transform cameraPosition;

    [ SerializeField ]
    public Transform playerRotation;
    
    private Vector2 lookDir;
    public float currentX;
    public float currentY;
    public PairManager pairManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        PlayerMovement active = pairManager.activePlayer;
        
        if(!active.isActivePlayer)
        {
            return;
        }
        currentX += lookDir.x * sensitivity;
        currentY -= lookDir.y * sensitivity;

        currentY = Mathf.Clamp( currentY, yMinValue, yMaxValue );
        
       
        transform.position = cameraPosition.position;
            
        Quaternion playerRot = Quaternion.Euler( 0.0f, currentX, 0.0f );
        playerRotation.rotation = playerRot;

        Quaternion rotation = Quaternion.Euler( currentY, currentX, 0.0f );
        transform.rotation = rotation;
        cameraPosition.rotation = rotation;
       

    }

    public void onLook( InputAction.CallbackContext ctx )
    {
        lookDir = ctx.ReadValue<Vector2>();
    }
}