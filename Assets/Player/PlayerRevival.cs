using System;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

public class PlayerRevival : SignalReceiver
{
    private bool playerInside;
    private GameObject player;
    private bool active;
    

    protected override void OnSignalUpdate()
    {
        active = AnyActive;
    }

    private void Update()
    {
        if(playerInside && active )
        {
            playerInside = false;
            PairManager.Instance.SpawnPlayer2();
            Destroy( player );
        }
    }

    private void OnTriggerEnter( Collider other )
    {
        if( other.name == "Conductive Box" )
        {
            playerInside = true;
            player = other.gameObject;
        }
    }

    private void OnTriggerExit( Collider other )
    {
        if( other.name == "Conductive Box" )
        {
            playerInside = false;
            player = null;
        }
    }
}
