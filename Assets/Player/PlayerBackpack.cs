using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerBackpack : MonoBehaviour
{
    [ ReadOnly ]
    public bool occupied;

    private PlayerMovement player;

    [ NonSerialized ]
    public Rigidbody current;

    public bool playerDeployed = false;

    private void Start()
    {
        player = GetComponent<PlayerMovement>();
    }

    public static event Action<GameObject> OnBackpacked;

    public void tryInsert( Rigidbody item )
    {
        if( player.grab.checkWallRange( player.transform.position, player.transform.forward, player.grab.holdDistance + 0.25f ) )
        {
            return;
        }
        player.grab.release();
        if( occupied )
        {
            DropToHands();
        }
        item.isKinematic = true;
        var colliders = item.GetComponentsInChildren<Collider>();
        foreach( var col in colliders )
        {
            if (col.gameObject.CompareTag( "Battery" ))
                continue;
            col.enabled = false;
        }

        item.transform.SetParent( player.backPackPos );
        if( item == player.other.rb )
        {
            player.other.grab.canGrab = false;
            player.other.thisPlayerSwitchable = false;
            player.other.animator.SetBool( "Grabbed", true );
        }

        var augment = item.GetComponent<AugmentBase>();
        if( augment )
        {
            player.currentEquipped = augment;
            augment.Equip( player );
        }

        item.transform.localRotation = player.backPackPos.localRotation;
        item.transform.localPosition = Vector3.zero;
        current = item;
        occupied = true;
        OnBackpacked?.Invoke( item.gameObject );
    }

    public void Deploy( Vector3 force )
    {
        Ray ray = new Ray( player.transform.position, -current.transform.forward );
        if( Physics.Raycast( ray, 1.0f ) )
        {
            return;
        }

        current.transform.SetParent( null );
        current.transform.position = new Vector3( current.transform.position.x, current.transform.position.y + 1.5f,
            current.transform.position.z );
        current.isKinematic = false;
        current.AddForce( force, ForceMode.VelocityChange );
        if( current == player.other.rb )
        {
            player.other.grab.canGrab = true;
            playerDeployed = true;
            player.other.thisPlayerSwitchable = true;
            player.other.playerColl.enabled = true;
            player.other.conductorColl.enabled = true;
            player.other.animator.SetBool( "Grabbed", false );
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
        }

        occupied = false;
    }

    public void DropToHands()
    {
        if( player.grab.checkWallRange( player.transform.position, current.transform.forward, player.grab.holdDistance + 0.25f ) )
        {
            return;
        }
        current.transform.SetParent( null );
        current.transform.position = player.cameraPosition.position + player.cameraPosition.forward * 1.5f;
        current.isKinematic = false;
        if( current == player.other.rb )
        {
            player.other.grab.canGrab = false;
            player.other.playerColl.enabled = true;
            player.other.conductorColl.enabled = true;
            player.other.playerColl.gameObject.layer = player.grab.heldObjectLayer;
            current.freezeRotation = false;
        }
        else
        {
            current.GetComponent<Collider>().enabled = true;
            current.gameObject.layer = player.grab.heldObjectLayer;
        }
        if( player.currentEquipped )
        {
            player.currentEquipped.UnEquip();
        }

        Transform child = current.transform.Find( "InfluenceArea" );
        if( child is not null )
        {
            child.gameObject.layer = player.grab.heldObjectLayer;
            child.GetComponent<Collider>().enabled = true;
        }

        player.grab.grabbedObject = current;

        occupied = false;
        
    }
}
