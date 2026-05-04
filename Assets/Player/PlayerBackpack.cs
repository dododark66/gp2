using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class PlayerBackpack : MonoBehaviour
{
    private static readonly int Grabbed = Animator.StringToHash( "Grabbed" );

    [ ReadOnly ]
    public bool occupied;

    private PlayerClass player;

    [ NonSerialized ]
    public Rigidbody current;

    public bool playerDeployed = false;

    private Renderer backpackObjectRenderer;

    public Quaternion itemRotation;
    public Quaternion prevItemRotation;

    public static event Action<GameObject> OnBackpacked;

    [ HideInInspector ]
    public UnityEvent<GameObject> OnBackpackedNonStatic;

    private void Awake()
    {
        OnBackpackedNonStatic = new UnityEvent<GameObject>();
    }

    private void Start()
    {
        player = GetComponent<PlayerClass>();
    }


    public void tryInsert( Rigidbody item )
    {
        if( player.grab.checkWallRange( player.transform.position, player.transform.forward,
               player.grab.holdDistance + 0.25f ) )
        {
            return;
        }

        Quaternion saved = itemRotation;
        player.grab.ClearGrab();
        if( occupied )
        {
            DropToHands();
        }

        prevItemRotation = saved;
        item.isKinematic = true;
        var colliders = item.GetComponentsInChildren<Collider>();
        foreach( var col in colliders )
        {
            if( col.gameObject.CompareTag( "Battery" ) )
                continue;
            col.enabled = false;
        }

        item.transform.SetParent( player.backPackPos, false );
        if( player.otherPlayer != null && item == player.otherPlayer.rb )
        {
            player.otherPlayer.grab.canGrab = false;
            player.otherPlayer.thisPlayerSwitchable = false;
            player.otherPlayer.movement.animator.SetBool( Grabbed, true );
            item.transform.localRotation = Quaternion.identity;
            item.transform.localPosition = new Vector3( 0, 1, 0 );
            backpackObjectRenderer = player.otherPlayer.bodyRenderer;
        }
        else
        {
            item.transform.localRotation = Quaternion.Euler( 90, 0, 0 );
            item.transform.localPosition = Vector3.zero;
            backpackObjectRenderer = item.GetComponent<Renderer>();
        }

        var augment = item.GetComponent<AugmentBase>();
        if( augment )
        {
            player.currentEquipped = augment;
            augment.Equip( player );
        }

        AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_playerAttach, player.transform.position );
        backpackObjectRenderer.enabled = false;
        current = item;
        occupied = true;
        OnBackpacked?.Invoke( item.gameObject );
        OnBackpackedNonStatic.Invoke( item.gameObject );
    }

    public void Deploy( Vector3 force )
    {
        Ray ray = new Ray( player.transform.position, -current.transform.forward );
        if( Physics.Raycast( ray, 1.0f ) )
        {
            return;
        }

        current.transform.SetParent( null, false );
        current.transform.position = new Vector3( transform.position.x, transform.position.y + 1.5f,
            transform.position.z );
        current.isKinematic = false;
        current.AddForce( force, ForceMode.VelocityChange );

        if( player.otherPlayer && current == player.otherPlayer.rb )
        {
            current.transform.rotation = player.transform.rotation;
            playerDeployed = true;
            player.otherPlayer.grab.canGrab = true;
            player.otherPlayer.thisPlayerSwitchable = true;
            player.otherPlayer.playerColl.enabled = true;
            player.otherPlayer.conductorColl.enabled = true;
            player.otherPlayer.rb.freezeRotation = true;
            player.otherPlayer.movement.colliderCenterHeight = 0.8125f;
            player.otherPlayer.movement.colliderHeight = 1.625f;
            player.otherPlayer.movement.animator.SetBool( Grabbed, false );
        }
        else
        {
            current.GetComponent<Collider>().enabled = true;
            Transform child = current.transform.Find( "InfluenceArea" );
            if( child is not null )
            {
                child.GetComponent<Collider>().enabled = true;
            }
        }

        if( player.currentEquipped )
        {
            player.currentEquipped.UnEquip();
            player.currentEquipped = null;
        }

        AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_playerThrow, player.transform.position );
        backpackObjectRenderer.enabled = true;
        occupied = false;
        OnBackpackedNonStatic.Invoke( null );
    }

    public void DropToHands()
    {
        if( player.grab.checkWallRange( player.transform.position, player.transform.forward,
               player.grab.holdDistance + 0.25f ) )
        {
            return;
        }

        current.transform.SetParent( null, false );
        current.transform.position = player.cameraPosition.position + player.cameraPosition.forward * 1.5f;
        current.isKinematic = false;
        if( player.otherPlayer != null && current == player.otherPlayer.rb )
        {
            player.otherPlayer.grab.canGrab = false;
            player.otherPlayer.playerColl.enabled = true;
            player.otherPlayer.conductorColl.enabled = true;
            player.otherPlayer.playerColl.gameObject.layer = player.grab.heldObjectLayer;
            current.freezeRotation = false;
        }
        else
        {
            current.GetComponent<Collider>().enabled = true;
            Transform child = current.transform.Find( "InfluenceArea" );
            if( child is not null )
            {
                child.GetComponent<Collider>().enabled = true;
            }

            current.gameObject.layer = player.grab.heldObjectLayer;
        }

        if( player.currentEquipped )
        {
            player.currentEquipped.UnEquip();
            player.currentEquipped = null;
        }

        player.grab.SetRelativeRotation( prevItemRotation );
        player.grab.grabbedObject = current;
        backpackObjectRenderer.enabled = true;
        occupied = false;
        OnBackpackedNonStatic.Invoke( null );
    }
}