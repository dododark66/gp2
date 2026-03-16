using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PairManager : MonoBehaviour
{
    [ Header( "References" ) ]
    [ SerializeField ]
    private PlayerMovement robotA;

    [ SerializeField ]
    private PlayerMovement robotB;

    [ SerializeField ]
    private Camera mainCamera;

    [ SerializeField ]
    private PlayerCamera playerCamera;

    [ Header( "Transition Settings" ) ]
    [ SerializeField ]
    private float transitionDuration;
    [SerializeField] private AnimationCurve swapCurve = AnimationCurve.EaseInOut( 0,0,1,1 );

    public PlayerMovement activePlayer;

    public PlayerMovement inactivePlayer;

    private bool isCameraTransitioning;

    private bool pressed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activePlayer = robotA;
        inactivePlayer = robotB;
        
        inactivePlayer.setActive( false );
        activePlayer.setActive( true );

        playerCamera.cameraPosition = activePlayer.cameraPosition;
        playerCamera.playerRotation = activePlayer.playerModel;
        
        AttachInstant( activePlayer );
    }

    // Update is called once per frame
    void Update()
    {
        if( pressed )
        {
            swap();
        }
    }

    private void AttachInstant( PlayerMovement player )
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
        if( isCameraTransitioning )
            return;
        PlayerMovement previousActive = activePlayer;
        previousActive.setActive( false );
        activePlayer = inactivePlayer;
        inactivePlayer = previousActive;

        StartCoroutine( SwapCamera( previousActive, activePlayer ) );
    }

    IEnumerator SwapCamera( PlayerMovement from, PlayerMovement to )
    {
        isCameraTransitioning = true;
        Transform fromPos = from.cameraPosition;
        Transform toPos = to.cameraPosition;

        playerCamera.cameraPosition = null;
        playerCamera.playerRotation = null;

        float startPitch = fromPos.transform.rotation.eulerAngles.x;
        float endPitch = toPos.transform.rotation.eulerAngles.x;
        float startYaw = fromPos.transform.rotation.eulerAngles.y;
        float endYaw = fromPos.transform.rotation.eulerAngles.y;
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
        playerCamera.playerRotation = to.playerModel;
        playerCamera.cameraPosition = toPos;
        
        to.setActive( true );

        isCameraTransitioning = false;

    }
}
