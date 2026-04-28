using System;
using Player;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerClass : MonoBehaviour
{
    public bool isActivePlayer;

    [ ReadOnly ]
    public PlayerGrab grab;

    [ Header( "Deployment Settings" ) ]
    [ SerializeField ]
    private float forwardForce = 15;

    [ SerializeField ]
    private float upwardsForce = 30;

    [ Header( "Dependencies" ) ]
    [ SerializeField ]
    public Rigidbody rb;

    public Transform playerModel;

    public Transform cameraPosition;

    public CapsuleCollider playerColl;

    public Collider conductorColl;

    public PlayerInputClass input;

    public PlayerMovement movement;

    public SkinnedMeshRenderer bodyRenderer;
    public SkinnedMeshRenderer viewModel;
    public PlayerScanAbility scanAbility;

    [ Header( "Debug" ) ]
    [ ReadOnly ]
    public Transform backPackPos;

    [ ReadOnly ]
    public PlayerBackpack backPack;

    [ ReadOnly ]
    public AugmentBase currentEquipped;

    [ ReadOnly ]
    public bool thisPlayerSwitchable;

    public PlayerClass otherPlayer;

    [ ReadOnly ]
    public bool isFlipped;

    [ ReadOnly ]
    public RaycastHit groundedHit;

    [ ReadOnly ]
    private LayerMask heldObjectLayer;

    [ ReadOnly ]
    public Animator animator;

    [ ReadOnly ]
    public Animator viewModelAnimator;

    [ ReadOnly ]
    public float camrotangle;

    [ ReadOnly ]
    public Transform modelHead;

    [ ReadOnly ]
    public Transform modelNeck;

    public float headRotation;

    private bool flipping;
    private bool animkill;

    private Quaternion startFlipRot;
    private Quaternion targetFlipRot;

    private float fliptimer;
    private float targetAngle;

    private void Start()
    {
        movement = GetComponent<PlayerMovement>();
        movement.animator = animator;
        movement.viewModelAnimator = viewModelAnimator;
        rb = GetComponent<Rigidbody>();
        movement.Initialize( rb );

        scanAbility = GetComponent<PlayerScanAbility>();
        scanAbility.Initialize( movement );
    }

    public void SetupGrab()
    {
        grab = GetComponent<PlayerGrab>();
        grab.cameraPosition = cameraPosition;
        thisPlayerSwitchable = true;
    }

    public void setActive( bool active )
    {
        isActivePlayer = active;
        viewModel.enabled = active;
        bodyRenderer.enabled = !active;
        if( backPack.occupied && backPack.current != otherPlayer.rb )
        {
            backPack.current.GetComponent<Renderer>().enabled = !active;
        }

        if( !active )
        {
            if( otherPlayer )
            {
                otherPlayer.input.InputMap.InputDir = input.InputMap.InputDir;
                otherPlayer.input.InputMap.Crouch = input.InputMap.Crouch;
            }
            input.UnbindPlayerInput();
            input.InputMap.InputDir = Vector2.zero;
            //playerModel.transform.localRotation = Quaternion.identity;
            input.InputMap.Crouch = false;
            input.InputMap.Jump = false;
        }
    }

    public void ResetPlayer( Transform spawnpoint )
    {
        rb.linearVelocity = Vector3.zero;
        transform.position = spawnpoint.position;
        transform.rotation = spawnpoint.rotation;
        if( otherPlayer && backPack.current == otherPlayer.rb )
            backPack.Deploy( Vector3.zero );
        else if( backPack.occupied )
            Destroy( backPack.current );
        grab.release();
    }

    private void FixedUpdate()
    {
        if( !input )
            return;

        playerColl.center = new Vector3( playerColl.center.x, movement.colliderCenterHeight, playerColl.center.z );
        playerColl.height = movement.colliderHeight;
        cameraPosition.localPosition = new Vector3( 0, movement.cameraHeight, 0 );

        if( !thisPlayerSwitchable )
        {
            headRotation = 0;
            return;
        }

        headRotation = cameraPosition.rotation.eulerAngles.x;
        if( headRotation > 180 ) headRotation -= 360;
        headRotation = Mathf.Clamp( headRotation, -45, 45 );

        if( flipping )
        {
            fliptimer += Time.deltaTime;
            float t = fliptimer / 0.5f;
            t = Mathf.Clamp01( t );
            transform.rotation = Quaternion.Slerp( startFlipRot, targetFlipRot, t );
            camrotangle = Mathf.Lerp( camrotangle, targetAngle, t );
            headRotation = Mathf.Lerp( 0, headRotation, t );
            if( t >= 1 )
            {
                flipping = false;
                transform.rotation = targetFlipRot;
                fliptimer = 0.0f;
            }
        }

        movement.MovementUpdate( ref input.InputMap );
        scanAbility.ScanUpdate( ref input.InputMap );

        if( !isActivePlayer )
            return;

        if( input.InputMap.Attach )
            TryAttach();
        if( input.InputMap.Detach )
            TryDetach();
        if( input.InputMap.Activate )
            TryActivate();

        grab.currentTargetType = grab.checkTarget( out RaycastHit hit );
        if( input.InputMap.Grab )
        {
            input.InputMap.Grab = false;
            if( !grab.grabbedObject )
                grab.tryInteract( hit );
            else
                grab.release();
        }
    }

    private void TryAttach()
    {
        if( grab.isHolding )
        {
            input.InputMap.Attach = false;
            backPack.tryInsert( grab.grabbedObject );
        }
        else if( !grab.isHolding && backPack.occupied )
        {
            input.InputMap.Attach = false;
            backPack.DropToHands();
        }
    }

    private void TryDetach()
    {
        if( backPack.occupied )
        {
            input.InputMap.Detach = false;
            backPack.Deploy( (transform.forward * forwardForce) +
                             (transform.up * upwardsForce) );
        }
    }

    private void TryActivate()
    {
        if( currentEquipped )
        {
            input.InputMap.Activate = false;
            currentEquipped.Toggle();
        }
    }

    public void SetPlayerFlip( Quaternion startRot, Quaternion targetRot )
    {
        startFlipRot = startRot;
        targetFlipRot = targetRot;
        targetAngle = 0;
        flipping = true;
    }

    public void TryFlip( Vector3 toDir, float target )
    {
        if( flipping )
            return;
        startFlipRot = transform.rotation;
        Vector3 curForward = transform.forward;
        targetFlipRot = Quaternion.LookRotation( curForward, -toDir );
        movement.gravityDir = toDir;
        targetAngle = target;
        flipping = true;
    }
}