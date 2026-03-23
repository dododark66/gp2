using System;
using Interactable;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrab : MonoBehaviour
{
    [ Header( "References" ) ]
    public Transform cameraPosition;

    [ SerializeField ]
    private Rigidbody playerRb;

    public Collider playerColl;

    [ Header( "Grab Settings" ) ]
    [ SerializeField ]
    private float maxReach;

    [ SerializeField ]
    private float holdDistance;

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

    private Collider grabbedObjectColl;
    private Quaternion relativeRot;
    private PlayerMovement player;

    [ ReadOnly ]
    public bool canGrab = true;

    private LayerMask layerMask;
    

    private enum TargetType
    {
        None = default,
        Grabbable,
        Pressable,
        Player
    }

    private void Start()
    {
        player = GetComponent<PlayerMovement>();
        layerMask = LayerMask.GetMask( "Wall" );
    }

    void Update()
    {
        if( !player.isActivePlayer )
        {
            return;
        }

        TargetType target = checkTarget( out RaycastHit hit );

        if( pressed )
        {
            pressed = false;
            if( !grabbedObject )
            {
                tryInteract( hit, target );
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
        if( Physics.Raycast( grabbedObject.position, (cameraPosition.position - grabbedObject.position).normalized,
               (cameraPosition.position - grabbedObject.position).magnitude, layerMask ) )
        {
            release();
            return;
        }

        Vector3 targetPos = cameraPosition.position + cameraPosition.forward * holdDistance;

        Vector3 toTarget = targetPos - grabbedObject.position;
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

    private void tryInteract( RaycastHit hit, TargetType target )
    {
        var layer = LayerMask.NameToLayer("HeldObject");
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
            grabbedObject.gameObject.layer = layer;
            for( var i = 0; i < grabbedObject.transform.childCount; ++i )
            {
                grabbedObject.transform.GetChild( i ).gameObject.layer = layer;
            }
            relativeRot = Quaternion.Inverse( cameraPosition.rotation ) * grabbedObject.rotation;
        }

        if( target == TargetType.Player )
        {
            if( !canGrab )
                return;
            grabbedObject = player.other.rb;
            player.other.grab.canGrab = false;
            player.other.conductorColl.enabled = false;
            grabbedObjectColl = player.other.playerColl;
            grabbedObjectColl.gameObject.layer = layer;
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
            player.other.grab.canGrab = true;
            player.other.conductorColl.enabled = true;
            grabbedObjectColl.gameObject.layer = LayerMask.NameToLayer( "Player" );
        }
        else
        {
            grabbedObject.gameObject.layer = LayerMask.NameToLayer( "Default" );
            for( var i = 0; i < grabbedObject.transform.childCount; ++i )
            {
                var child = grabbedObject.transform.GetChild( i ).gameObject;
                if( child.name == "InfluenceArea" )
                {
                    child.layer = LayerMask.NameToLayer( "Ignore Raycast" );
                }
                else
                {
                    child.layer = LayerMask.NameToLayer( "Default" );
                }
            }
        }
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
}