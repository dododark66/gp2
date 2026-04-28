using System;
using System.Collections;
using TMPro;
using Tooling.DevConsole;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
    public RawImage deathScreen;
    public TMP_Text crosshair;
    private bool respawnAllowed;

    private void Start()
    {
        deathScreen.enabled = false;
    }


    [ConsoleCommand("kill", "kills player and resets level", true)]
    public void DieAndReset()
    {
        deathScreen.enabled = true;
        crosshair.enabled = false;
        respawnAllowed = false;
        deathScreen.color = Color.black;
        LevelManager.Instance.ResetLevel();
        PairManager.Instance.activePlayer.input.UnbindPlayerInput();
        PairManager.Instance.playerCamera.UnbindPlayerInput();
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
                deathScreen.color = Color.white;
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
            crosshair.enabled = true;
            PairManager.Instance.activePlayer.setActive( true );
            PairManager.Instance.activePlayer.input.BindPlayerInput();
            PairManager.Instance.playerCamera.BindPlayerInput( PlayerInputHolder.Instance.m_input );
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
