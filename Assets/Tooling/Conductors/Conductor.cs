using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Tooling.SignalLogic;
using UnityEngine;
using UnityEngine.Serialization;
using Object = UnityEngine.Object;

namespace Tooling.Conductors
{
    [ RequireComponent( typeof(Rigidbody) ) ]
    public class Conductor : MonoBehaviour
    {
        [ Title( "Configuration" ) ]
        [ LabelText( "Enable Physics" ) ]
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
        [ BoxGroup( "useInfluence/Settings" ) ]
        [ HorizontalGroup( "useInfluence/Settings/TypeRow" ) ]
        [ LabelText( "Shape" ) ]
        public InfluenceTypes influenceType;

        [ ToggleGroup( "useInfluence" ) ]
        [ BoxGroup( "useInfluence/Settings" ) ]
        [ HorizontalGroup( "useInfluence/Settings/TypeRow" ) ]
        [ HideLabel, SuffixLabel( "Show influence" ) ]
        public bool debugShowInfluenceInEditor;

        [ ToggleGroup( "useInfluence" ) ]
        [ BoxGroup( "useInfluence/Settings" ) ]
        [ ShowIf( "influenceType", InfluenceTypes.Box ) ]
        [ SuffixLabel( "axis multiplier" ) ]
        public Vector3 boxScale = Vector3.zero;

        [ ToggleGroup( "useInfluence" ) ]
        [ BoxGroup( "useInfluence/Settings" ) ]
        [ ShowIf( "influenceType", InfluenceTypes.Sphere ) ]
        [ MinValue( 0.5f ), MaxValue( 5.0f ), SuffixLabel( "multiplier" ) ]
        public float sphereScale = 1.0f;

        [ Title( "Static Links" ) ]
        [ SerializeField ]
        private List<Conductor> _staticLinks = new();

        private BoxCollider _boxCollider;
        private SphereCollider _sphereCollider;

        public IReadOnlyCollection<Conductor> StaticLinks => _staticLinks;

        public bool IsPowered { get; private set; }

        private readonly HashSet<Conductor> _touching = new();

        public IReadOnlyCollection<Conductor> Touching => _touching;

        private void OnValidate()
        {
            foreach( var link in _staticLinks )
                if( link is not null && !link.StaticLinks.Contains( this ) )
                    link.AddStaticLink( this );

            var allConductors = FindObjectsByType<Conductor>( FindObjectsSortMode.None );
            foreach( var conductor in allConductors )
                if( conductor != this &&
                    conductor.StaticLinks.Contains( this ) &&
                    !_staticLinks.Contains( conductor ) )
                    conductor.RemoveStaticLink( this );

            if( !useInfluence ) return;

            var influenceChild = transform.Find( "InfluenceCollider" );
            if( influenceChild is null ) return;

            _boxCollider = influenceChild.GetComponent<BoxCollider>();
            _sphereCollider = influenceChild.GetComponent<SphereCollider>();

            ApplyInfluenceSize();
        }

        private void ApplyInfluenceSize()
        {
            if( _boxCollider is not null )
                _boxCollider.size = transform.localScale + boxScale;
            if( _sphereCollider is not null )
                _sphereCollider.radius = (transform.localScale.magnitude / 2f) + sphereScale;
        }

        private bool HasConductorInRange()
        {
            var colliders = influenceType switch
            {
                InfluenceTypes.Box => Physics.OverlapBox(
                    transform.position,
                    (transform.localScale + boxScale) / 2f ),
                InfluenceTypes.Sphere => Physics.OverlapSphere(
                    transform.position,
                    (transform.localScale.magnitude / 2f) + sphereScale ),
                _ => Array.Empty<Collider>()
            };

            foreach( var col in colliders )
                if( col.gameObject != gameObject && col.TryGetComponent<Conductor>( out _ ) )
                    return true;
            return false;
        }

        public void Awake()
        {
            foreach( var link in _staticLinks )
                if( link is not null && !link.StaticLinks.Contains( this ) )
                    link.AddStaticLink( this );

            if( !useInfluence ) return;

            switch( influenceType )
            {
                case InfluenceTypes.Box:
                {
                    var boxChild = new GameObject( "InfluenceCollider" );
                    boxChild.transform.SetParent( transform );
                    boxChild.transform.localPosition = Vector3.zero;
                    _boxCollider = boxChild.gameObject.AddComponent<BoxCollider>();
                    _boxCollider.isTrigger = true;
                    _boxCollider.center = Vector3.zero;
                    _boxCollider.size = transform.localScale + boxScale;
                    break;
                }
                case InfluenceTypes.Sphere:
                {
                    var sphereChild = new GameObject( "InfluenceCollider" );
                    sphereChild.transform.SetParent( transform );
                    sphereChild.transform.localPosition = Vector3.zero;
                    _sphereCollider = sphereChild.gameObject.AddComponent<SphereCollider>();
                    _sphereCollider.isTrigger = true;
                    _sphereCollider.center = Vector3.zero;
                    _sphereCollider.radius = (transform.localScale.magnitude / 2f) + sphereScale;
                    break;
                }
                default: break;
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

        public void AddStaticLink( Conductor conductor )
        {
            if( !_staticLinks.Contains( conductor ) )
                _staticLinks.Add( conductor );
        }

        public void RemoveStaticLink( Conductor conductor )
        {
            _staticLinks.Remove( conductor );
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
            if( !Application.isPlaying &&
                useInfluence &&
                debugShowInfluenceInEditor &&
                ElectricityDebugSettings.ShowInfluencePreview )
            {
                Gizmos.color = HasConductorInRange()
                    ? new Color( 0f, 1f, 0f, 0.25f )
                    : new Color( 1f, 0f, 0f, 0.25f );

                switch( influenceType )
                {
                    case InfluenceTypes.Box:
                        Gizmos.DrawWireCube( transform.position, transform.localScale + boxScale );
                        break;
                    case InfluenceTypes.Sphere:
                        Gizmos.DrawWireSphere( transform.position, (transform.localScale.magnitude / 2f) + sphereScale );
                        break;
                    default: break;
                }
            }

            if( !ElectricityDebugSettings.ShowElectricityGraph ) return;

            var color = IsPowered ? Color.softYellow : Color.cyan;
            DrawUtility.DrawSphere( transform.position, 0.15f, color );

            var allConnections = _staticLinks.Concat( _touching );
            foreach( var connection in allConnections )
            {
                if( connection == null ) continue;
                DrawUtility.DrawLine( transform.position, connection.transform.position, color );
                DrawUtility.DrawFlowIndicator( transform.position, connection.transform.position, color );
            }
        }
#endif
    }
}