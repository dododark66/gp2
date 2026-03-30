using System;
using UnityEngine;

public class GravityAugment : AugmentBase
{
    
    void Start()
    {
        
    }

    private void FixedUpdate()
    {
        if( !isActive || !owner )
            return;
        
        owner.rb.AddForce( -Vector3.up * (Physics.gravity.y * 2), ForceMode.Acceleration );
        
    }


    public override void Toggle()
    {
        base.Toggle();
        if( isActive )
        {
            owner.rb.useGravity = false;
            owner.TryFlip( Vector3.up, 180 );
            //owner.camrotangle = 180;
            owner.isFlipped = true;
            Debug.Log("active");
        }
        else
        {
            owner.rb.useGravity = true;
            owner.TryFlip( Vector3.down, 0 );
            //owner.camrotangle = 0;
            owner.isFlipped = false;
            Debug.Log("inactive");
        }
    }
    public override void UnEquip()
    {
        owner.rb.useGravity = true;
        owner.TryFlip( Vector3.down, 0 );
        //owner.camrotangle = 0;
        owner.isFlipped = false;
        base.UnEquip();
    }
}
