using System;
using UnityEngine;

public abstract class AugmentBase : MonoBehaviour
{
   protected bool isActive;
   protected PlayerMovement owner;
   protected Vector3 startPos;
   protected Quaternion startRot;

   protected Rigidbody rb;

   public virtual bool Toggleable => true;

   protected virtual void Awake()
   {
      rb = GetComponent<Rigidbody>();
      onAwake();
   }

   protected virtual void onAwake()
   {
      
   }

   private void Start()
   {
      startPos = transform.position;
      startRot = transform.rotation;
   }

   public virtual void Equip( PlayerMovement newOwner )
   {
      owner = newOwner;
      isActive = false;
      enabled = true;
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
   }
}
