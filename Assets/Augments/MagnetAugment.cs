using System;
using UnityEngine;

public class MagnetAugment : AugmentBase
{
    [ Header( "Magnet Settings" ) ]
    [ SerializeField ]
    private float Radius = 5.0f;

    [ SerializeField ]
    private float Strength = 10.0f;

    private void FixedUpdate()
    {
        if( !isActive || !owner )
            return;
        Pull();
    }

    private void Pull()
    {
        Collider[] colliders = Physics.OverlapSphere( transform.position, Radius );

        foreach( var col in colliders )
        {
            if( !col.TryGetComponent<Rigidbody>( out var rb ) )
                continue;
            if( rb.isKinematic )
                continue;
            Vector3 dir = (transform.position - rb.position).normalized;
            rb.AddForce( dir * Strength, ForceMode.Acceleration );
        }
    }
}
