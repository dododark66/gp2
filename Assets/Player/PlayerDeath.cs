using System;
using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private void OnTriggerEnter( Collider other )
    {
        if( other.CompareTag( "Player" ) )
        {
            PairManager.Instance.deathScreen.DieAndReset();
        }
    }
}
