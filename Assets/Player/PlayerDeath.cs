using System;
using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public MeshRenderer deathScreen;
    public float timeToRespawn;
    void Start()
    {
        deathScreen.enabled = false;
    }

    private void OnTriggerEnter( Collider other )
    {
        if( other.CompareTag( "Player" ) )
        {
            deathScreen.enabled = true;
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
        }
        else
        {
            PairManager.Instance.SpawnPlayer1();
        }

        float time = 0;
        while( time >= 0 )
        {
            time += Time.deltaTime;
            if( time > timeToRespawn )
            {
                Debug.Log( "ass" );
                deathScreen.enabled = false;
                break;
            }
            yield return null;
        }

        
    }
}
