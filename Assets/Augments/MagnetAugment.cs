using FMOD.Studio;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class MagnetAugment : AugmentBase
{
    [ Header( "Magnet Settings" ) ]
    [ SerializeField ]
    private float Radius = 5.0f;

    [ SerializeField ]
    private float Strength = 10.0f;

    private EventInstance activeInstance;

    protected override void Start()
    {
        base.Start();
        activeInstance = AudioManager.Instance.CreateEventInstance( FMODEvents.Instance.m_magnetActive );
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

        if( isActive )
        {
            AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_magnetEnabled, transform.position );

            activeInstance.getPlaybackState( out PLAYBACK_STATE playbackState );
            if( playbackState == PLAYBACK_STATE.STOPPED )
            {
                activeInstance.start();
            }
        }
        else
        {
            AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_magnetDisabled, transform.position );

            activeInstance.stop( STOP_MODE.ALLOWFADEOUT );
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere( transform.position, Radius );
    }
}