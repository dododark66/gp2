using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class DeathScreen : MonoBehaviour
{
    public MeshRenderer deathScreen;
    private bool respawnAllowed;

    private void Start()
    {
        deathScreen.enabled = false;
    }


    public void DieAndReset()
    {
        deathScreen.enabled = true;
        respawnAllowed = false;
        deathScreen.material.color = Color.black;
        LevelManager.Instance.ResetLevel();
        PairManager.Instance.activePlayer.setActive( false );
        BindInput();
        StartCoroutine( PlayerDeathSequence() );
    }
    
    private IEnumerator PlayerDeathSequence()
    {
        float time = 0;
        while( time < 2 )
        {
            time += Time.deltaTime;
            if( time >= 2  )
            {
                deathScreen.material.color = Color.white;
                respawnAllowed = true;
                break;
            }
            yield return null;
        }
    }

    private void OnAction(InputAction.CallbackContext ctx)
    {
        if( respawnAllowed )
        {
            deathScreen.enabled = false;
            PairManager.Instance.activePlayer.setActive( true );
            PairManager.Instance.activePlayer.input.BindPlayerInput();
            respawnAllowed = false;
            UnbindInput();   
        }
    }

    private void BindInput()
    {
        PlayerInputHolder.Instance.m_input.actions[ "Respawn" ].performed += OnAction;
        PlayerInputHolder.Instance.m_input.actions[ "Respawn" ].canceled += OnAction;
    }

    private void UnbindInput()
    {
        PlayerInputHolder.Instance.m_input.actions[ "Respawn" ].performed -= OnAction;
        PlayerInputHolder.Instance.m_input.actions[ "Respawn" ].canceled -= OnAction;
    }
}
