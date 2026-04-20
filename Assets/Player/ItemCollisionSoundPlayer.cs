using System;
using FMOD.Studio;
using UnityEngine;

public class ItemCollisionSoundPlayer : MonoBehaviour
{
    private float collisionForce;
    private float previousVel;
    private Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if( !rb )
            return;
        if( (previousVel - rb.linearVelocity.magnitude) < 0 ) 
        {
            collisionForce = (1 - (1 / (1 + rb.linearVelocity.magnitude * 0.2f))) * 0.65f;
            collisionForce = Mathf.Clamp( collisionForce, 0.34f, 0.65f );
            EventInstance collide = AudioManager.Instance.CreateEventInstance( FMODEvents.Instance.m_itemCollision );
            collide.setParameterByName( "Force", collisionForce );
            collide.set3DAttributes( FMODUnity.RuntimeUtils.To3DAttributes( gameObject ) );
            collide.start();
            collide.release();
        }
        previousVel = rb.linearVelocity.magnitude;
        
    }
}
