using System;
using System.Collections;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

public class PlayerRevival : SignalReceiver
{
    private bool playerInside;
    private GameObject player;
    private bool active;

    public Transform insidePos;
    

    protected override void OnSignalUpdate()
    {
        active = AnyActive;
    }

    private void Update()
    {
        if(playerInside && active )
        {
            playerInside = false;
            StartCoroutine( ReviveSequence() );
        }
    }

    private IEnumerator ReviveSequence()
    {
        Rigidbody rb = player.GetComponent<Rigidbody>();
        Transform trans = player.transform;
        rb.AddForce( new Vector3( 0, 0, -10 ), ForceMode.VelocityChange );
        rb.freezeRotation = true;
        float time = 0;
        while( time < 3  )
        {
            time += Time.deltaTime;
            if( time >= 3 && playerInside == false )
            {
                PairManager.Instance.SpawnPlayer2( trans );
                Destroy( player );
                break;
            }
            yield return null;
        }
    }

    private void OnTriggerEnter( Collider other )
    {
        if( other.name == "Conductive Box" )
        {
            playerInside = true;
            player = other.gameObject;
            PairManager.Instance.activePlayer.grab.release();
            player.transform.localRotation = Quaternion.identity;
            player.transform.position = insidePos.position;
        }
    }

    private void OnTriggerExit( Collider other )
    {
        if( other.name == "Conductive Box" )
        {
            playerInside = false;
        }
    }
}
