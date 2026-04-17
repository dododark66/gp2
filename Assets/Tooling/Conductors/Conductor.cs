using System;
using System.Collections.Generic;
using System.Linq;
using FMOD.Studio;
using FMODUnity;
using Sirenix.OdinInspector;
using Tooling.SignalLogic;
using UnityEngine;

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
            Capsule,
        }

        [ DisableIf( "@UnityEngine.Application.isPlaying" ) ]
        [ ToggleGroup( "useInfluence", "Area of Influence" ) ]
        public bool useInfluence = true;

        [ ToggleGroup( "useInfluence" ) ]
        [ BoxGroup( "useInfluence/Settings" ) ]
        [ HorizontalGroup( "useInfluence/Settings/TypeRow" ) ]
        [ LabelText( "Shape" ) ]
        [ DisableIf( "@UnityEngine.Application.isPlaying" ) ]
        public InfluenceTypes influenceType;

        [ ToggleGroup( "useInfluence" ) ]
        [ BoxGroup( "useInfluence/Settings" ) ]
        [ HorizontalGroup( "useInfluence/Settings/TypeRow" ) ]
        [ HideLabel, SuffixLabel( "Show influence" ) ]
        [ DisableIf( "@UnityEngine.Application.isPlaying" ) ]
        public bool debugShowInfluenceInEditor;

        [ ToggleGroup( "useInfluence" ) ]
        [ BoxGroup( "useInfluence/Settings" ) ]
        [ ShowIf( "influenceType", InfluenceTypes.Box ) ]
        [ SuffixLabel( "added scale" ) ]
        public Vector3 boxScale = Vector3.zero;

        [ ToggleGroup( "useInfluence" ) ]
        [ BoxGroup( "useInfluence/Settings" ) ]
        [ ShowIf( "influenceType", InfluenceTypes.Sphere ) ]
        [ MinValue( 0.001f ), MaxValue( 10.0f ), SuffixLabel( "added scale" ) ]
        public float sphereScale = 1.0f;

        [ ToggleGroup( "useInfluence" ) ]
        [ BoxGroup( "useInfluence/Settings" ) ]
        [ ShowIf( "influenceType", InfluenceTypes.Capsule ) ]
        [ MinValue( -0.5f ), MaxValue( 10.0f ), SuffixLabel( "x = radius, y = height" ) ]
        public Vector2 capsuleScale = Vector2.zero;

        [ ToggleGroup( "useInfluence" ) ]
        [ BoxGroup("useInfluence/Settings") ]
        public Vector3 colliderCenter = Vector3.zero;

        [ Title( "Static Links" ) ]
        [ SerializeField ]
        private List<Conductor> _staticLinks = new();

        private BoxCollider _boxCollider;
        private SphereCollider _sphereCollider;
        private CapsuleCollider _capsuleCollider;

        private Vector3 _lastBoxScale;
        private float _lastSphereScale;
        private Vector2 _lastCapsuleScale;
        private bool _powerSuppressed = false;

        private EventReference collisionSfx;
        private Rigidbody rb;
        private float collisionForce;

    public IReadOnlyCollection<Conductor> StaticLinks => _staticLinks;

        public bool IsPowered { get; private set; }

        public void SetPowerSuppressed( bool suppressed )
        {
            _powerSuppressed = suppressed;

            var influenceChild = transform.Find( "InfluenceArea" );
            if( influenceChild is not null )
                influenceChild.gameObject.SetActive( !suppressed );

            if( !suppressed ) return;
            foreach( var other in _touching )
            {
                other.ForceDisconnectFrom( this );
            }

            _touching.Clear();
            IsPowered = false;
        }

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

        private int CheckCapsuleOverlap()
        {
            var radius = (transform.localScale.magnitude / 2f) + capsuleScale.x;
            var halfHeight = (transform.localScale.y / 2f) + capsuleScale.y;
            var top = transform.position + Vector3.up * halfHeight;
            var bottom = transform.position - Vector3.up * halfHeight;

            var countTop = Physics.OverlapSphereNonAlloc( top, radius, _overlapBuffer );
            if( countTop > 0 ) return countTop;
            return Physics.OverlapSphereNonAlloc( bottom, radius, _overlapBuffer );
        }

        public void EnsureInfluenceCollider()
        {
            var influenceChild = transform.Find( "InfluenceArea" );

            if( !useInfluence )
            {
                if( influenceChild is not null )
                    DestroyImmediate( influenceChild.gameObject );
                _boxCollider = null;
                _sphereCollider = null;
                _capsuleCollider = null;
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
                    if( child.GetComponent<SphereCollider>() is { } sc ) DestroyImmediate( sc );
                    if( child.GetComponent<CapsuleCollider>() is { } cc ) DestroyImmediate( cc );
                    _sphereCollider = null;
                    _capsuleCollider = null;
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
                    _boxCollider.center = colliderCenter;
                    break;
                }
                case InfluenceTypes.Sphere:
                {
                    if( child.GetComponent<BoxCollider>() is { } bc ) DestroyImmediate( bc );
                    if( child.GetComponent<CapsuleCollider>() is { } cc ) DestroyImmediate( cc );
                    _boxCollider = null;
                    _capsuleCollider = null;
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
                    _sphereCollider.center = colliderCenter;
                    break;
                }
                case InfluenceTypes.Capsule:
                {
                    if( child.GetComponent<BoxCollider>() is { } bc ) DestroyImmediate( bc );
                    if( child.GetComponent<SphereCollider>() is { } sc ) DestroyImmediate( sc );
                    _boxCollider = null;
                    _sphereCollider = null;
                    _capsuleCollider = child.GetComponent<CapsuleCollider>();
                    if( _capsuleCollider == null )
                    {
#if UNITY_EDITOR
                        if( !Application.isPlaying )
                            _capsuleCollider = UnityEditor.Undo.AddComponent<CapsuleCollider>( child.gameObject );
                        else
#endif
                            _capsuleCollider = child.gameObject.AddComponent<CapsuleCollider>();
                    }

                    if( _capsuleCollider == null ) return;
                    _capsuleCollider.isTrigger = true;
                    _capsuleCollider.center = colliderCenter;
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
            if( _capsuleCollider is not null )
            {
                _capsuleCollider.radius = (transform.localScale.magnitude / 2f) + capsuleScale.x;
                _capsuleCollider.height = transform.localScale.y * 2f + capsuleScale.y;
            }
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
                InfluenceTypes.Capsule => CheckCapsuleOverlap(),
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

            EnsureInfluenceCollider();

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

        public void Start()
        {
            rb = GetComponent<Rigidbody>();
            collisionSfx = FMODEvents.Instance.m_itemCollision;
        }

        public void Update()
        {
            if( !useInfluence ) return;
            if( boxScale != _lastBoxScale ||
                !Mathf.Approximately( sphereScale, _lastSphereScale ) ||
                capsuleScale != _lastCapsuleScale )
            {
                ApplyInfluenceSize();
                _lastBoxScale = boxScale;
                _lastSphereScale = sphereScale;
                _lastCapsuleScale = capsuleScale;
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

        private void OnCollisionEnter( Collision collision )
        {
                collisionForce = (1 - (1 / (1 + collision.relativeVelocity.magnitude * 0.2f))) * 0.65f;
                if( collisionForce > 0.34f )
                {
                    EventInstance collide = AudioManager.Instance.CreateEventInstance( FMODEvents.Instance.m_itemCollision );
                    collide.setParameterByName( "Force", collisionForce);
                    collide.set3DAttributes( FMODUnity.RuntimeUtils.To3DAttributes( gameObject ) );
                    collide.start();
                    collide.release();
                }

                if( IsPowered )
                {
                    AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_circuitryEnabled, transform.position );
                }
        }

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
                var color = HasConductorInRange()
                    ? new Color( 0f, 1f, 0f, 0.25f )
                    : new Color( 1f, 0f, 0f, 0.25f );

                switch( influenceType )
                {
                    case InfluenceTypes.Box:
                        DrawUtility.DrawCube( transform.position, transform.localScale + boxScale, color );
                        break;
                    case InfluenceTypes.Sphere:
                        DrawUtility.DrawSphere( transform.position,
                            (transform.localScale.magnitude / 2f) + sphereScale, color );
                        break;
                    case InfluenceTypes.Capsule:
                        break;
                    default: break;
                }
            }

            if( !ElectricityDebugSettings.ShowElectricityGraph ) return;

            var powColor = IsPowered ? Color.softYellow : Color.cyan;
            DrawUtility.DrawSphere( transform.position, 0.15f, powColor );

            var allConnections = _staticLinks.Concat( _touching );
            foreach( var connection in allConnections )
            {
                if( connection == null ) continue;
                DrawUtility.DrawLine( transform.position, connection.transform.position, powColor );
                DrawUtility.DrawFlowIndicator( transform.position, connection.transform.position, powColor );
            }
        }
#endif
    }
}