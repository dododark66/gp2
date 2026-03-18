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

        public enum InfluenceTypes
        {
            Box,
            Sphere,
        }

        [ ToggleGroup( "useInfluence", "Area of Influence" ) ]
        public bool useInfluence = true;

        [ ToggleGroup( "useInfluence" ) ]
        public InfluenceTypes influenceType;

        [ ToggleGroup( "useInfluence" ) ]
        [ ShowIf( "influenceType", InfluenceTypes.Box ) ]
        [ SuffixLabel( "axis multiplier" ) ]
        public Vector3 boxScale = Vector3.one;

        [ ToggleGroup( "useInfluence" ) ]
        [ ShowIf( "influenceType", InfluenceTypes.Sphere ) ]
        [ MinValue( 0.5f ), MaxValue( 5.0f ), SuffixLabel( "multiplier" ) ]
        public float sphereScale = 1.0f;

        [ Title( "Static Links" ) ]
        [ SerializeField ]
        private List<Conductor> _staticLinks = new();

        public IReadOnlyCollection<Conductor> StaticLinks => _staticLinks;

        public bool IsPowered { get; private set; }

        private readonly HashSet<Conductor> _touching = new();

        public IReadOnlyCollection<Conductor> Touching => _touching;

        public void Awake()
        {
            if( useInfluence )
            {
                switch( influenceType )
                {
                    case InfluenceTypes.Box:
                    {
                        var boxInfluence = gameObject.AddComponent<BoxCollider>();
                        boxInfluence.isTrigger = true;
                        boxInfluence.center = Vector3.zero;
                        boxInfluence.size = boxScale;
                        break;
                    }
                    case InfluenceTypes.Sphere:
                    {
                        var sphereInfluence = gameObject.AddComponent<SphereCollider>();
                        sphereInfluence.isTrigger = true;
                        sphereInfluence.center = Vector3.zero;
                        sphereInfluence.radius = sphereScale;
                        break;
                    }
                    default: break;
                }
            }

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
                Tooling.SignalLogic.GizmoUtility.DrawFlowIndicator( transform.position, connection.transform.position );
            }
        }
#endif
    }
}