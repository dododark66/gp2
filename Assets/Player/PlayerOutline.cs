using UnityEngine;
using UnityEngine.VFX;

namespace Player
{
    public class PlayerOutline : MonoBehaviour
    {
        [ SerializeField ]
        private VisualEffectAsset outlinerAsset;

        [ SerializeField ]
        private Color visibleColor = new(0f, 0.9f, 1f, 1f);

        [ SerializeField ]
        private Color occludedColor = new(1f, 0.5f, 0f, 1f);

        [ SerializeField, Range( 0f, 1f ) ]
        private float fillOpacity = 0.25f;

        [ SerializeField ]
        private float exponent = 3f;

        [ SerializeField ]
        private LayerMask occlusionMask = Physics.DefaultRaycastLayers;

        private VisualEffect vfx;
        private Camera refCamera;

        private static readonly int FillColorID = Shader.PropertyToID( "OutlinerFillColor" );
        private static readonly int StrokeColorID = Shader.PropertyToID( "OutlinerStrokeColor" );
        private static readonly int SplitColorID = Shader.PropertyToID( "SplitColors" );
        private static readonly int MeshID = Shader.PropertyToID( "Mesh" );
        private static readonly int ExponentID = Shader.PropertyToID( "Exponent" );

        private void Awake()
        {
            var mf = GetComponent<MeshFilter>() ?? GetComponentInChildren<MeshFilter>();
            if( mf == null )
            {
                Debug.LogWarning( $"PlayerOutline on {gameObject.name} found no MeshFilter." );
                return;
            }

            var go = new GameObject( "PlayerOutlineVFX" );
            go.transform.SetParent( transform, false );

            vfx = go.AddComponent<VisualEffect>();
            vfx.visualEffectAsset = outlinerAsset;
            vfx.SetMesh( MeshID, mf.sharedMesh );
            vfx.SetFloat( ExponentID, exponent );
            vfx.SetBool( SplitColorID, true );
            vfx.SetVector4( FillColorID, new Vector4( visibleColor.r, visibleColor.g, visibleColor.b, fillOpacity ) );
            vfx.SetVector4( StrokeColorID, visibleColor );

            refCamera = Camera.main;
        }

        private void Update()
        {
            if( vfx == null || refCamera == null ) return;

            var toPlayer = transform.position - refCamera.transform.position;
            var isOccluded = Physics.Raycast( refCamera.transform.position,
                toPlayer.normalized, toPlayer.magnitude, occlusionMask );

            var c = isOccluded ? occludedColor : visibleColor;
            vfx.SetVector4( StrokeColorID, c );
            vfx.SetVector4( FillColorID, new Vector4( c.r, c.g, c.b, isOccluded ? c.a : fillOpacity ) );
        }

        public void SetColor( Color color )
        {
            visibleColor = color;
            if( vfx == null ) return;
            vfx.SetVector4( StrokeColorID, color );
            vfx.SetVector4( FillColorID, new Vector4( color.r, color.g, color.b, fillOpacity ) );
        }
    }
}