using UnityEngine;
using UnityEngine.VFX;

namespace Rendering
{
    public class ScannableVFX : MonoBehaviour
    {
        [ SerializeField ]
        public VisualEffectAsset outlinerAsset;

        private VisualEffect vfx;
        private Scannable scannable;
        private MeshFilter meshFilter;

        private static readonly int FillColorID = Shader.PropertyToID( "OutlinerFillColor" );
        private static readonly int StrokeColorID = Shader.PropertyToID( "OutlinerStrokeColor" );
        private static readonly int SplitColorID = Shader.PropertyToID( "SplitColors" );
        private static readonly int MeshID = Shader.PropertyToID( "Mesh" );
        private static readonly int ExponentID = Shader.PropertyToID( "Exponent" );

        private void Awake()
        {
            scannable = GetComponent<Scannable>();
            meshFilter = GetComponent<MeshFilter>() ?? GetComponentInChildren<MeshFilter>();

            var go = new GameObject( "OutlinerVFX" );
            go.transform.SetParent( transform, false );

            vfx = go.AddComponent<VisualEffect>();
            vfx.visualEffectAsset = outlinerAsset;
            vfx.enabled = false;

            if( meshFilter != null )
                vfx.SetMesh( MeshID, meshFilter.sharedMesh );

            if( ScanInfoTag.Settings != null )
                vfx.SetFloat( ExponentID, ScanInfoTag.Settings.falloffExponent );

            vfx.SetBool( SplitColorID, false );
        }

        public void Activate()
        {
            vfx.enabled = true;
            UpdateColor();
        }

        public void Deactivate()
        {
            vfx.enabled = false;
        }

        private void Update()
        {
            if( !vfx.enabled ) return;
            UpdateColor();
            if( scannable.FadeProgress <= 0f )
                Deactivate();
        }

        private void UpdateColor()
        {
            var c = scannable.EffectiveColor;
            var alpha = scannable.FadeProgress;
            vfx.SetVector4( FillColorID, new Vector4( c.r, c.g, c.b, alpha ) );
            vfx.SetVector4( StrokeColorID, new Vector4( c.r, c.g, c.b, alpha ) );
        }
    }
}