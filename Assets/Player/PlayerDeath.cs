using System;
using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    void Start()
    {
        
    }

    private void OnTriggerEnter( Collider other )
    {
        if( other.CompareTag( "Player" ) )
        {
            StartCoroutine( PlayerDeathSequence() );
        }
    }

    private IEnumerator PlayerDeathSequence()
    {
        PairManager.Instance.activePlayer.setActive( false );
        Destroy( PairManager.Instance.activePlayer.gameObject );
        Destroy( PairManager.Instance.inactivePlayer.gameObject );
        if( PairManager.Instance.bothPlayersActive )
        {
            PairManager.Instance.SpawnPlayers();
            yield return null;
        }
        else
        {
            PairManager.Instance.SpawnPlayer1();
            yield return null;
        }
    }
}
