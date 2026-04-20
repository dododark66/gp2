using System;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

public class PlayerRevival : SignalReceiver
{
    private bool playerInside;
    private PlayerClass player;
    private bool active;
    

    protected override void OnSignalUpdate()
    {
        active = AnyActive;
    }

    private void Update()
    {
        if(player&& active && player.Dead )
        {
            player.Dead = false;
            player.thisPlayerSwitchable = true;
            PairManager.Instance.forceSwap = true;
            player.playerColl.material = player.pMaterial;
            player.animator.SetBool( "Dead", false );
        }
    }

    private void OnTriggerEnter( Collider other )
    {
        if( other.CompareTag( "Player" ) )
        {
            player = other.GetComponent<PlayerClass>();
        }
    }
}
