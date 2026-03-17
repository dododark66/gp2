using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tooling.Interactable
{
    [ RequireComponent( typeof(Rigidbody) ) ]
    public class PickupableBehaviour : MonoBehaviour, IInteractable
    {
        [ Title( "Physical Properties" ) ]
        [ SerializeField ]
        [ MinValue( 0.5f ) ]
        public float weight = 0.5f;

        [ SerializeField ]
        [ MinValue( 0.5f ) ]
        public float drag = 0.5f;

        [ SerializeField ]
        [ MinValue( 0.1f ), MaxValue( 5f ) ]
        public float gravityScale = 1f;

        [ SerializeField ]
        public bool useGravity = true;

        [ SerializeField ]
        public bool isBackpackable;

        private Rigidbody _rigidbody;

        public void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            ApplyPhysicsConfig();
        }

        public void FixedUpdate()
        {
            _rigidbody.AddForce( Physics.gravity * ((gravityScale - 1f) * _rigidbody.mass) );
        }

        private void ApplyPhysicsConfig()
        {
            if( _rigidbody is null ) return;
            _rigidbody.mass = weight;
            _rigidbody.linearDamping = drag;
            _rigidbody.useGravity = useGravity;
        }

        public void Interact()
        {
        }
    }
}