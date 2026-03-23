using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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

            var allConductors = FindObjectsByType<Conductor>();
            foreach( var conductor in allConductors )
                if( conductor != this &&
                    conductor.StaticLinks.Contains( this ) &&
                    !_staticLinks.Contains( conductor ) )
                    conductor.RemoveStaticLink( this );
        }

        public void EnsureInfluenceColliderEditor()
        {
            var influenceChild = transform.Find( "InfluenceArea" );

            if( !useInfluence )
            {
                if( influenceChild is not null )
                    DestroyImmediate( influenceChild.gameObject );
                _boxCollider = null;
                _sphereCollider = null;
                return;
            }

            if( influenceChild is null && transform != null )
            {
                influenceChild = new GameObject( "InfluenceArea" ).transform;
                influenceChild.SetParent( transform );
                influenceChild.localPosition = Vector3.zero;
            }

            SetupColliderOnChild( influenceChild );
        }

        private void SetupColliderOnChild( Transform child )
        {
            child.gameObject.layer = LayerMask.NameToLayer( "Ignore Raycast" );
            switch( influenceType )
            {
                case InfluenceTypes.Box:
                {
                    if( child.GetComponent<SphereCollider>() is { } sc )
                        DestroyImmediate( sc );
                    _sphereCollider = null;
                    _boxCollider = child.GetComponent<BoxCollider>();
                    if( _boxCollider == null )
                    {
#if UNITY_EDITOR
                        if( !Application.isPlaying )
                            _boxCollider = UnityEditor.Undo.AddComponent<BoxCollider>( child.gameObject );
                        else
#endif
                            _boxCollider = child.gameObject.AddComponent<BoxCollider>();
                    }

                    if( _boxCollider == null ) return;
                    _boxCollider.isTrigger = true;
                    _boxCollider.center = Vector3.zero;
                    break;
                }
                case InfluenceTypes.Sphere:
                {
                    if( child.GetComponent<BoxCollider>() is { } bc )
                        DestroyImmediate( bc );
                    _boxCollider = null;
                    _sphereCollider = child.GetComponent<SphereCollider>();
                    if( _sphereCollider == null )
                    {
#if UNITY_EDITOR
                        if( !Application.isPlaying )
                            _sphereCollider = UnityEditor.Undo.AddComponent<SphereCollider>( child.gameObject );
                        else
#endif
                            _sphereCollider = child.gameObject.AddComponent<SphereCollider>();
                    }

                    if( _sphereCollider == null ) return;
                    _sphereCollider.isTrigger = true;
                    _sphereCollider.center = Vector3.zero;
                    break;
                }
            }

            ApplyInfluenceSize();
        }

        private void ApplyInfluenceSize()
        {
            if( _boxCollider is not null )
                _boxCollider.size = transform.localScale + boxScale;
            if( _sphereCollider is not null )
                _sphereCollider.radius = (transform.localScale.magnitude / 2f) + sphereScale;
        }

        private readonly Collider[] _overlapBuffer = new Collider[ 16 ];

        private bool HasConductorInRange()
        {
            var count = influenceType switch
            {
                InfluenceTypes.Box => Physics.OverlapBoxNonAlloc(
                    transform.position,
                    (transform.localScale + boxScale) / 2f,
                    _overlapBuffer ),
                InfluenceTypes.Sphere => Physics.OverlapSphereNonAlloc(
                    transform.position,
                    (transform.localScale.magnitude / 2f) + sphereScale,
                    _overlapBuffer ),
                _ => 0
            };

            for( var i = 0; i < count; i++ )
            {
                var col = _overlapBuffer[ i ];
                if( col.gameObject == gameObject ) continue;
                var conductor = col.GetComponent<Conductor>() ?? col.GetComponentInParent<Conductor>();
                if( conductor is not null && conductor != this )
                    return true;
            }

            return false;
        }

        private void ForceDisconnect( GameObject item )
        {
            if( item != gameObject ) return;
            foreach( var other in _touching )
                other.ForceDisconnectFrom( this );

            _touching.Clear();
        }

        private void ForceDisconnectFrom( Conductor conductor )
        {
            _touching.Remove( conductor );
        }

        private void OnEnable()
        {
            PlayerBackpack.OnBackpacked += ForceDisconnect;
        }

        public void Awake()
        {
            ElectricityManager.Instance.RegisterConductor( this );

            foreach( var link in _staticLinks )
                if( link is not null && !link.StaticLinks.Contains( this ) )
                    link.AddStaticLink( this );

            EnsureInfluenceColliderEditor();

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
            var conductor = other.GetComponent<Conductor>()
                            ?? other.GetComponentInParent<Conductor>();
            if( conductor is not null && conductor != this )
                _touching.Add( conductor );
        }

        private void OnTriggerExit( Collider other )
        {
            var conductor = other.GetComponent<Conductor>()
                            ?? other.GetComponentInParent<Conductor>();
            if( conductor is not null && conductor != this )
                _touching.Remove( conductor );
        }

        private void OnDisable()
        {
            PlayerBackpack.OnBackpacked -= ForceDisconnect;
            ElectricityManager.Instance.UnregisterConductor( this );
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