using System.Collections;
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
    private Transform modelHead;
    private Transform modelNeck;

    private Vector2 lookDir;

    [ Header( "Debug" ) ]
    [ ReadOnly ]
    public float currentX;

    [ ReadOnly ]
    public float currentY;
    [ ReadOnly ]
    public float prevX;
    [ ReadOnly ]
    public float prevY;

    public MeshRenderer deathScreen;

    private Camera mainCamera;

    private float bodyYrot;

    private float timer = 0;

    public bool kms;


    void Start()
    {
        mainCamera = Camera.main;
        if( deathScreen )
        {
            deathScreen.enabled = false;
        }

        if( SceneManager.GetActiveScene().name != "MainScene" )
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        
    }

    void LateUpdate()
    {
        PlayerClass active = pairManager.activePlayer;
        PlayerClass inactive = pairManager.inactivePlayer;

        if( inactive )
        {
            inactive.modelHead.localRotation = Quaternion.Euler(-inactive.headRotation, 0 , 0);
        }

        if( active )
        {
            active.modelHead.localRotation = Quaternion.Euler( -active.headRotation, 0, 0 );
        }

        if( !active || !active.isActivePlayer )
        {
            prevY = currentY;
            return;
        }



        modelHead = active.modelHead;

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
        
        bodyYrot = currentX;
        
        
        Quaternion playerRot = Quaternion.Euler( 0.0f, bodyYrot, active.camrotangle );
        active.transform.rotation = playerRot;
        Quaternion rotation = Quaternion.Euler( currentY, currentX, active.camrotangle );
        mainCamera.transform.rotation = rotation;
        cameraPosition.rotation = rotation;

        if( kms )
        {
            kms = false;
            deathScreen.enabled = true;
            LevelManager.Instance.ResetLevel();
            StartCoroutine( PlayerDeathSequence() );
        }
        
    }
    
    private IEnumerator PlayerDeathSequence()
    {
        float time = 0;
        while( time < 6 )
        {
            time += Time.deltaTime;
            if( time > 2 && time < 6 )
            {
                deathScreen.material.color = Color.white;
            }
            if( time >= 6 )
            {
                deathScreen.enabled = false;
                deathScreen.material.color = Color.black;
                break;
            }
            yield return null;
        }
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