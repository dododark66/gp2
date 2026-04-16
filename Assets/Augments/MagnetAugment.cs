using FMOD;
using FMOD.Studio;
using UnityEngine;
using Debug = UnityEngine.Debug;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class MagnetAugment : AugmentBase
{
    [ Header( "Magnet Settings" ) ]
    [ SerializeField ]
    private float Radius = 5.0f;

    [ SerializeField ]
    private float Strength = 10.0f;

    protected override void Start()
    {
        SetAudio( FMODEvents.Instance.m_magnetActive, FMODEvents.Instance.m_magnetEnabled, FMODEvents.Instance.m_magnetDisabled );
        base.Start();
    }

    private void FixedUpdate()
    {
        if( !isActive || !owner )
            return;
        Pull();
    }

    private void Pull()
    {
        Collider[] results = Physics.OverlapSphere( transform.position, Radius );

        foreach( Collider col in results )
        {
            if( !col.TryGetComponent<Rigidbody>( out var otherRb ) )
                continue;
            if( otherRb.isKinematic )
                continue;
            Vector3 dir = (transform.position - otherRb.position).normalized;
            otherRb.AddForce( dir * Strength, ForceMode.Acceleration );
        }
    }

    public override void Toggle()
    {
        bool currentlyActive = isActive;
        base.Toggle();
        if( isActive == currentlyActive )
        {
            return;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere( transform.position, Radius );
    }
}