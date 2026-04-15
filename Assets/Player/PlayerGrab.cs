using Interactable;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrab : MonoBehaviour
{
    private static readonly int Grabbed = Animator.StringToHash( "Grabbed" );
    private static readonly int InAir = Animator.StringToHash( "InAir" );

    [ Header( "References" ) ]
    public Transform cameraPosition;

    [ SerializeField ]
    private Rigidbody playerRb;

    public Collider playerColl;

    [ Header( "Grab Settings" ) ]
    [ SerializeField ]
    private float maxReach;

    public float holdDistance;

    [ SerializeField ]
    private float followStrength;

    [ SerializeField ]
    private float followDamping;

    [ SerializeField ]
    private float rotationStrength;

    [ SerializeField ]
    private float rotationDamping;

    [ Header( "Debug" ) ]
    [ ReadOnly ]
    public bool pressed;

    [ ReadOnly ]
    public bool isHolding;

    [ ReadOnly ]
    public Rigidbody grabbedObject;
    
    [ ReadOnly ]
    public bool canGrab = true;

    [ ReadOnly ]
    public LayerMask heldObjectLayer;
    
    private Collider grabbedObjectColl;
    
    private LayerMask wallLayer;
    private LayerMask playerLayer;
    private LayerMask defaultLayer;
    private LayerMask ignoreRaycastLayer;
    private LayerMask playerMask;
    
    private Quaternion relativeRot;
    
    private Vector3 grabbedobjpos;

    private PlayerMovement player;

    public enum TargetType
    {
        None = default,
        Grabbable,
        Pressable,
        Player
    }
    

    [ HideInInspector ]
    public TargetType currentTargetType;

    private void Start()
    {
        player = GetComponent<PlayerMovement>();
        wallLayer = LayerMask.GetMask( "Wall" );
        playerMask = LayerMask.GetMask( "Player" );
        playerLayer = LayerMask.NameToLayer( "Player" );
        heldObjectLayer = LayerMask.NameToLayer( "HeldObject" );
        defaultLayer = LayerMask.NameToLayer( "Default" );
        ignoreRaycastLayer = LayerMask.NameToLayer( "Ignore Raycast" );
    }

    void Update()
    {
        if( !player.isActivePlayer )
        {
            return;
        }

        currentTargetType = checkTarget( out RaycastHit hit );

        if( pressed )
        {
            pressed = false;
            if( !grabbedObject )
            {
                tryInteract( hit );
            }
            else
            {
                release();
            }
        }
    }

    private void FixedUpdate()
    {
        if( !grabbedObject ) return;
        if( grabbedObject == player.other.rb )
        {
            grabbedobjpos = new Vector3( grabbedObject.position.x, grabbedObject.position.y - 0.5f,
                grabbedObject.position.z );
        }
        else
        {
            grabbedobjpos = grabbedObject.position;
        }

        Vector3 grabbedToCamera = cameraPosition.position - grabbedobjpos;

        if( checkWallRange( grabbedobjpos, grabbedToCamera.normalized, grabbedToCamera.magnitude ) )
        {
            release();
            return;
        }

        Vector3 targetPos = cameraPosition.position + cameraPosition.forward * holdDistance;
        
        Vector3 toTarget = targetPos - grabbedobjpos;
        Vector3 force = toTarget * followStrength - grabbedObject.linearVelocity * followDamping;

        grabbedObject.AddForce( force, ForceMode.Acceleration );

        Quaternion targetRot = cameraPosition.rotation * relativeRot;
        Quaternion delta = targetRot * Quaternion.Inverse( grabbedObject.rotation );

        delta.ToAngleAxis( out float angle, out Vector3 axis );

        if( angle > 180.0f )
        {
            angle -= 360.0f;
        }

        Vector3 torque = axis * (angle * Mathf.Deg2Rad * rotationStrength) -
                         grabbedObject.angularVelocity * rotationDamping;

        grabbedObject.AddTorque( torque, ForceMode.Acceleration );
        isHolding = true;
    }

    private void tryInteract( RaycastHit hit )
    {
        TargetType target = currentTargetType;
        if( target == TargetType.Grabbable )
        {
            if( !hit.collider ) return;
            Rigidbody rb = hit.rigidbody;
            if( !rb ) return;
            if( rb == player.other.grab.grabbedObject )
            {
                player.other.grab.release();
            }

            grabbedObject = rb;
            grabbedObjectColl = hit.collider;
            grabbedObject.gameObject.layer = heldObjectLayer;

            relativeRot = Quaternion.Inverse( cameraPosition.rotation ) * grabbedObject.rotation;
        }

        if( target == TargetType.Player )
        {
            if( !canGrab )
                return;
            grabbedObject = player.other.rb;
            grabbedObject.freezeRotation = false;
            
            player.other.animator.SetBool( Grabbed, true );
            player.other.animator.SetBool( InAir, true );
            player.other.grab.canGrab = false;
            player.other.thisPlayerSwitchable = false;
            player.other.playerColl.center = new Vector3( 0, 0.5f, 0 );
            player.other.playerColl.height = 1;
            
            grabbedObjectColl = player.other.playerColl;
            grabbedObjectColl.gameObject.layer = heldObjectLayer;

            relativeRot = Quaternion.Inverse( cameraPosition.rotation ) * grabbedObject.rotation;
        }

        if( target == TargetType.Pressable )
        {
            if( hit.collider.gameObject.TryGetComponent( out IInteractable interactable ) )
            {
                interactable.Interact();
            }
        }
    }

    public void release()
    {
        if( !grabbedObjectColl )
            return;
        if( grabbedObject == player.other.rb )
        {
            player.other.thisPlayerSwitchable = true;
            player.other.grab.canGrab = true;
            player.other.conductorColl.enabled = true;
            player.other.rb.freezeRotation = true;
            player.other.dropped = true;
            
            player.other.SetPlayerFlip( player.other.transform.rotation,
                Quaternion.Euler( 0, player.other.transform.rotation.eulerAngles.y, 0 ) );
            
            player.other.playerColl.center = new Vector3( 0, 0.8125f, 0 );
            player.other.playerColl.height = 1.625f;
        }
        
        ClearGrab();
    }

    public void ClearGrab()
    {
        grabbedObjectColl = grabbedObject == player.other.rb
            ? player.other.playerColl
            : grabbedObject.GetComponent<Collider>();
        grabbedObjectColl.gameObject.layer = grabbedObject == player.other.rb ? playerLayer : defaultLayer;
        grabbedObject.angularVelocity = Vector3.zero;
        grabbedObject.linearVelocity = Vector3.zero;
        grabbedObject = null;
        isHolding = false;
    }
    
    TargetType checkTarget( out RaycastHit hit )
    {
        Ray ray = new Ray( cameraPosition.position, cameraPosition.forward );
        if( !Physics.Raycast( ray, out hit, maxReach ) )
            return TargetType.None;
        if( hit.collider.CompareTag( "Grabbable" ) )
            return TargetType.Grabbable;
        if( hit.collider.CompareTag( "Player" ) )
            return TargetType.Player;
        if( hit.collider.CompareTag( "Pressable" ) )
            return TargetType.Pressable;
        return TargetType.None;
    }

    private PlayerInput m_input;

    public void BindPlayerInput( PlayerInput _playerInput )
    {
        m_input = _playerInput;
        m_input.actions[ "Attack" ].performed += onInteract;
        m_input.actions[ "Attack" ].canceled += onInteract;
    }

    public void UnbindPlayerInput()
    {
        if( m_input is null )
        {
            return;
        }

        m_input.actions[ "Attack" ].performed -= onInteract;
        m_input.actions[ "Attack" ].canceled -= onInteract;
    }

    public void onInteract( InputAction.CallbackContext ctx )
    {
        pressed = ctx.ReadValueAsButton();
    }

    public bool checkWallRange( Vector3 origin, Vector3 direction, float distance )
    {
        Ray ray = new Ray( origin, direction );
        Debug.DrawRay( origin, direction );
        return Physics.Raycast( ray, distance, wallLayer, QueryTriggerInteraction.Ignore);
    }
}