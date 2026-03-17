using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Tooling.SignalLogic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tooling.Conductors
{
    [ RequireComponent( typeof(Rigidbody) ) ]
    public class Conductor : MonoBehaviour
    {
        [ SerializeField ]
        public bool physics = false;

        [ Title( "Static Links" ) ]
        [ SerializeField ]
        private List<Conductor> _staticLinks = new();

        public IReadOnlyCollection<Conductor> StaticLinks => _staticLinks;

        public bool IsPowered { get; private set; }

        private readonly HashSet<Conductor> _touching = new();

        public IReadOnlyCollection<Conductor> Touching => _touching;

        public void Awake()
        {
            gameObject.GetComponent<Collider>().isTrigger = true;
            var rb = gameObject.GetComponent<Rigidbody>();
            switch( physics )
            {
                case true:
                    rb.isKinematic = false;
                    rb.useGravity = true;
                    break;
                case false:
                    rb.isKinematic = true;
                    rb.useGravity = false;
                    break;
            }
        }

        public void SetPowered( bool powered ) => IsPowered = powered;

        private void OnCollisionStay( Collision collision )
        {
            if( collision.gameObject.TryGetComponent<Conductor>( out var other ) )
                _touching.Add( other );
        }

        private void OnCollisionExit( Collision collision )
        {
            if( collision.gameObject.TryGetComponent<Conductor>( out var other ) )
                _touching.Remove( other );
        }

        private void OnTriggerStay( Collider other )
        {
            if( other.TryGetComponent<Conductor>( out var conductor ) )
                _touching.Add( conductor );
        }

        private void OnTriggerExit( Collider other )
        {
            if( other.TryGetComponent<Conductor>( out var conductor ) )
                _touching.Remove( conductor );
        }

        private void OnDisable()
        {
            _touching.Clear();
            IsPowered = false;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if( !ElectricityDebugSettings.ShowElectricityGraph ) return;

            Gizmos.color = IsPowered ? Color.softYellow : Color.cyan;
            Gizmos.DrawSphere( transform.position, 0.15f );

            var allConnections = _staticLinks.Concat( _touching );
            foreach( var connection in allConnections )
            {
                if( connection == null ) continue;
                Gizmos.color = IsPowered ? Color.softYellow : Color.cyan;
                Gizmos.DrawLine( transform.position, connection.transform.position );
            }
        }
#endif
    }
}