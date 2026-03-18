using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerBackpack : MonoBehaviour
{
    [ReadOnly]
    public bool occupied;
    private PlayerMovement player;
    private Rigidbody current;

    private void Start()
    {
        player = GetComponent<PlayerMovement>();
    }

    public void tryInsert(Rigidbody item)
    {
        if( occupied ) return;
        player.grab.release();
        item.isKinematic = true;
        item.GetComponentInChildren<Collider>().enabled = false;
        item.transform.SetParent( player.backPackPos );
        item.transform.localRotation = player.backPackPos.localRotation;
        item.transform.localPosition = Vector3.zero;
        current = item;
        occupied = true;
    }

    public void Deploy(Vector3 force)
    {
        current.transform.SetParent( null );
        current.transform.position = new Vector3( current.transform.position.x, current.transform.position.y + 1.5f,
            current.transform.position.z );
        current.isKinematic = false;
        current.AddForce( force, ForceMode.VelocityChange );
        current.GetComponentInChildren<Collider>().enabled = true;
        occupied = false;
    }
}
