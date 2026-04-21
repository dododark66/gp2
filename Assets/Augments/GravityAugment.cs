using System;
using UnityEngine;

public class GravityAugment : AugmentBase
{
    private float timer;
    private bool flipAllowed;

    [ SerializeField ]
    private float timeBetweenFlip;
    
    protected override void Start()
    {
        flipAllowed = true;
    }

    private void FixedUpdate()
    {
        if( !owner )
            return;
        timer += Time.deltaTime;
        if( timer >= timeBetweenFlip || owner.movement.grounded)
        {
            flipAllowed = true;
        }

        if( isActive )
        {
            owner.rb.AddForce( -Vector3.up * (Physics.gravity.y * 2), ForceMode.Acceleration );
        } 
        
    }

    private void startTimer()
    {
        flipAllowed = false;
        owner.movement.grounded = false;
        timer = 0.0f;
    }


    public override void Toggle()
    {
        if( !owner || !flipAllowed )
            return;
        base.Toggle();
        startTimer();
        if( isActive )
        {
            owner.rb.useGravity = false;
            owner.TryFlip( Vector3.up, -180 );
            //owner.camrotangle = 180;
            owner.isFlipped = true;
        }
        else
        {
            owner.rb.useGravity = true;
            owner.TryFlip( Vector3.down, 0 );
            //owner.camrotangle = 0;
            owner.isFlipped = false;
        }
    }
    public override void UnEquip()
    {
        Debug.Log( owner.gameObject );
        if( owner.isFlipped )
        {
            owner.rb.useGravity = true;
            owner.TryFlip( Vector3.down, 0 );
            //owner.camrotangle = 0;
            owner.isFlipped = false;
        }
        base.UnEquip();
    }
}
