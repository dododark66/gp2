using System;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;
public abstract class AugmentBase : MonoBehaviour
{
   protected bool isActive;
   protected PlayerMovement owner;
   protected Vector3 startPos;
   protected Quaternion startRot;

   protected Rigidbody rb;

   protected EventReference activeSfx;
   protected EventReference enabledSfx;
   protected EventReference disabledSfx;
   
   private EventInstance activeInstance;


   public virtual bool Toggleable => true;

   protected virtual void Awake()
   {
      rb = GetComponent<Rigidbody>();
   }

   protected virtual void Start()
   {
      startPos = transform.position;
      startRot = transform.rotation;
      activeInstance = AudioManager.Instance.CreateEventInstance( activeSfx );
   }

   public virtual void Equip( PlayerMovement newOwner )
   {
      owner = newOwner;
      isActive = false;
      enabled = true;
   }

   public virtual void Update()
   {
      activeInstance.set3DAttributes( FMODUnity.RuntimeUtils.To3DAttributes( transform, rb ) );
   }

   public virtual void UnEquip()
   {
      isActive = false;
      enabled = false;
      owner = null;
   }

   public virtual void Toggle()
   {
      if( !Toggleable )
         return;
      isActive = !isActive;
      PlayAudio();
   }

   private void PlayAudio()
   {
      if( isActive )
      {
         AudioManager.Instance.PlayOneShot( enabledSfx, transform.position );

         activeInstance.getPlaybackState( out PLAYBACK_STATE playbackState );
         if( playbackState == PLAYBACK_STATE.STOPPED )
         {
            activeInstance.start();
         }
      }
      else
      {
         AudioManager.Instance.PlayOneShot( disabledSfx, transform.position );

         activeInstance.stop( STOP_MODE.ALLOWFADEOUT );
      }
   }

   public void SetAudio(EventReference a, EventReference e, EventReference d)
   {
      activeSfx = a;
      enabledSfx = e;
      disabledSfx = d;
   }
}
