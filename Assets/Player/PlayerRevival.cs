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
    private bool guyOnGround;
    public Animator animator;
    private Transform trans;
    private LayerMask mask;

    protected override void OnSignalUpdate()
    {
        active = AnyActive;
    }

    private void Start()
    {
        mask = LayerMask.GetMask( "Default" );
    }

    private void Update()
    {
        if(playerInside && active )
        {
            playerInside = false;
            StartCoroutine( ReviveSequence() );
        }

        if( player && active )
        {
            guyOnGround = groundCheck();
        }

        if(guyOnGround && player)
        {
            animator.SetBool( "Unfold", true );
        }
    }

    private IEnumerator ReviveSequence()
    {
        Rigidbody rb = player.GetComponent<Rigidbody>();
        trans = player.transform;
        rb.AddForce( new Vector3( 0, 0, -10 ), ForceMode.VelocityChange );
        rb.freezeRotation = true;
        float time = 0;
        while( time < 3  )
        {
            time += Time.deltaTime;
            if( time >= 3 && playerInside == false )
            {
                SwapIt();
                break;
            }
            yield return null;
        }
    }

    public void SwapIt()
    {
        PairManager.Instance.SpawnPlayer2( trans );
        Destroy( player );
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
    
    private bool groundCheck()
    {
        Ray ray = new Ray( player.transform.position, Vector3.down );

        if( Physics.SphereCast( ray, 0.4f, out var hit, 0.7f, ~mask ) )
        {
            return true;
        }
        return false;
    }
}
