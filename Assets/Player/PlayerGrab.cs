using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrab : MonoBehaviour
{
    [ Header( "References" ) ]
    [ SerializeField ]
    private Transform cameraPosition;

    [ SerializeField ]
    private Rigidbody playerRb;

    [ Header( "Grab Settings" ) ]
    [ SerializeField ]
    private float maxReach;

    [ SerializeField ]
    private float holdDistance;

    [ SerializeField ]
    private float followStrength;

    private bool pressed;
    private enum TargetType
    {
        None = default,
        Grabbable,
        Pressable
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    

    TargetType checkTarget( out RaycastHit hit )
    {
        Ray ray = new Ray( cameraPosition.position, cameraPosition.forward );
        if( !Physics.Raycast( ray, out hit, maxReach ) )
            return TargetType.None;
        if( hit.collider.CompareTag( "Grabbable" ) )
            return TargetType.Grabbable;
        if( hit.collider.CompareTag( "Pressable" ) )
            return TargetType.Pressable;
        return TargetType.None;
    }

    public void onInteract( InputAction.CallbackContext ctx )
    {
        pressed = ctx.ReadValueAsButton();
    }
}
