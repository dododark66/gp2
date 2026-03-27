using System;
using UnityEngine;

namespace Tooling.Gates
{
    [ RequireComponent( typeof(Rigidbody) ) ]
    public class GateDoorHalf : MonoBehaviour
    {
        private Gate _gate;

        private void Awake() => _gate = GetComponentInParent<Gate>();

        private void OnCollisionStay( Collision other )
        {
            if( !other.gameObject.CompareTag( "Grabbable" ) ) return;

            foreach( var contact in other.contacts )
            {
                if( !(Mathf.Abs( contact.normal.y ) > _gate.jamNormalThreshold) ) continue;
                _gate.SetJammedByHalf( gameObject, true );
                return;
            }

            _gate.SetJammedByHalf( gameObject, false );
        }

        private void OnCollisionExit( Collision other )
        {
            if( other.gameObject.CompareTag( "Grabbable" ) )
                _gate.SetJammedByHalf( gameObject, false );
        }
    }
}