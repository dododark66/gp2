using System;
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

    private PlayerClass player;

    private RaycastHit m_hit;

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
        player = GetComponent<PlayerClass>();
        wallLayer = LayerMask.GetMask( "Wall" );
        playerMask = LayerMask.GetMask( "Player" );
        heldObjectLayer = LayerMask.NameToLayer( "HeldObject" );
        defaultLayer = LayerMask.GetMask( "Default" );
        ignoreRaycastLayer = LayerMask.NameToLayer( "Ignore Raycast" );
    }

    private void Update()
    {
        currentTargetType = checkTarget( out var hit );
        m_hit = hit;
    }

    private void FixedUpdate()
    {
        if( !grabbedObject ) return;
        if( player.otherPlayer != null && !player.otherPlayer.Dead && grabbedObject == player.otherPlayer.rb )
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

    public void tryInteract( RaycastHit hit )
    {
        if( currentTargetType == TargetType.Grabbable )
        {
            if( !m_hit.collider ) return;
            Rigidbody rb = m_hit.rigidbody;
            if( !rb ) return;
            if( player.otherPlayer != null && rb == player.otherPlayer.grab.grabbedObject   )
            {
                player.otherPlayer.grab.release();
            }

            grabbedObject = rb;
            grabbedObjectColl = m_hit.collider;
            grabbedObject.gameObject.layer = heldObjectLayer;

            relativeRot = Quaternion.Inverse( cameraPosition.rotation ) * grabbedObject.rotation;
            player.backPack.itemRotation = relativeRot;
        }

        if( currentTargetType == TargetType.Player )
        {
            if( !canGrab )
                return;
            grabbedObject = player.otherPlayer.rb;
            grabbedObject.freezeRotation = false;
            
            player.otherPlayer.movement.animator.SetBool( Grabbed, true );
            player.otherPlayer.movement.animator.SetBool( InAir, true );
            player.otherPlayer.grab.canGrab = false;
            player.otherPlayer.thisPlayerSwitchable = false;
            player.otherPlayer.playerColl.center = new Vector3( 0, 0.5f, 0 );
            player.otherPlayer.playerColl.height = 1;
            
            grabbedObjectColl = player.otherPlayer.playerColl;
            playerLayer = grabbedObject.gameObject.layer;
            grabbedObjectColl.gameObject.layer = heldObjectLayer;

            relativeRot = Quaternion.Inverse( cameraPosition.rotation ) * grabbedObject.rotation;
            player.backPack.itemRotation = relativeRot;
        }

        if( currentTargetType == TargetType.Pressable )
        {
            if( m_hit.collider.gameObject.TryGetComponent( out IInteractable interactable ) )
            {
                interactable.Interact();
            }
        }
    }

    public void SetRelativeRotation(Quaternion rotation)
    {
        relativeRot = rotation;
        player.backPack.itemRotation = rotation;
    }

    public void release()
    {
        if( !grabbedObjectColl )
            return;
        if( player.otherPlayer != null && grabbedObject == player.otherPlayer.rb  )
        {
            
            player.otherPlayer.conductorColl.enabled = true;
            player.otherPlayer.rb.freezeRotation = true;
            
            player.otherPlayer.SetPlayerFlip( player.otherPlayer.transform.rotation,
                Quaternion.Euler( 0, player.otherPlayer.transform.rotation.eulerAngles.y, 0 ) );
            if( !player.otherPlayer.Dead )
            {
                player.otherPlayer.thisPlayerSwitchable = true;
                player.otherPlayer.grab.canGrab = true;
                player.otherPlayer.playerColl.center = new Vector3( 0, 0.8125f, 0 );
                player.otherPlayer.playerColl.height = 1.625f;
            }
            
        }
        
        ClearGrab();
    }

    public void ClearGrab()
    {
        if(  player.otherPlayer != null && grabbedObject == player.otherPlayer.rb )
        {
            grabbedObjectColl = player.otherPlayer.playerColl;
            grabbedObjectColl.gameObject.layer = playerLayer;
        }
        else
        {
            grabbedObjectColl = grabbedObject.GetComponent<Collider>();
            grabbedObjectColl.gameObject.layer = defaultLayer;
        }
        grabbedObject.angularVelocity = Vector3.zero;
        grabbedObject.linearVelocity = Vector3.zero;
        grabbedObject = null;
        isHolding = false;
    }
    
    public TargetType checkTarget( out RaycastHit hit )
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
    
    public bool checkWallRange( Vector3 origin, Vector3 direction, float distance )
    {
        Ray ray = new Ray( origin, direction );
        Debug.DrawRay( origin, direction );
        return Physics.Raycast( ray, distance, defaultLayer, QueryTriggerInteraction.Ignore);
    }
}