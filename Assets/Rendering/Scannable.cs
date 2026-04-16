using Sirenix.OdinInspector;
using UnityEngine;

namespace Rendering
{
    public class Scannable : MonoBehaviour
    {
        [ Title( "Visuals" ) ]
        public bool overrideColor;

        [ ShowIf( "overrideColor" ) ]
        public Color lightUpColor = new(0f, 0.9f, 1f, 1f);

        public Color EffectiveColor => overrideColor
            ? lightUpColor
            : ScanInfoTag.Settings != null
                ? ScanInfoTag.Settings.lightUpColor
                : lightUpColor;

        [ SuffixLabel( "Seconds" ) ]
        public float fadeDuration = 5f;

        [ Title( "Tag config" ) ]
        public bool hasTag;

        [ ShowIf( "hasTag" ) ]
        public string tagName;

        [ ShowIf( "hasTag" ) ]
        public string tagSubtext;

        private float fadeTimer;
        private bool isHighlighted;
        private ScanInfoTag infoTag;
        private Material fillMaterial;
        private Material strokeMaterial;
        private Renderer[] renderers;

        private static readonly int ColorID = Shader.PropertyToID( "_Color" );
        private static readonly int PushID = Shader.PropertyToID( "_Push" );

        public bool IsHighlighted => isHighlighted;
        public float FadeProgress => Mathf.Clamp01( fadeTimer / fadeDuration );

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>();
            fillMaterial = new Material( Shader.Find( "Hidden/Scanning/OutlinerFill" ) );
            strokeMaterial = new Material( Shader.Find( "Hidden/Scanning/OutlinerStroke" ) );
            strokeMaterial.SetFloat( PushID, 0.02f );

            foreach( var r in renderers )
                GhostScanPass.Register( r, fillMaterial, strokeMaterial );

            if( hasTag )
                infoTag = ScanInfoTag.Create( this );

            ApplyMaterialSettings();
        }

        private void ApplyMaterialSettings()
        {
            if( ScanInfoTag.Settings == null ) return;
            var s = ScanInfoTag.Settings;

            fillMaterial.SetFloat( Shader.PropertyToID( "_FalloffExponent" ), s.falloffExponent );
            fillMaterial.SetFloat( Shader.PropertyToID( "_BehindDepthColorScale" ), s.behindDepthColorScale );
            fillMaterial.SetFloat( Shader.PropertyToID( "_EmissionMultiplier" ), s.emissionMultiplier );
            fillMaterial.SetTexture( Shader.PropertyToID( "_BayerTexture" ), s.bayerTexture );

            strokeMaterial.SetFloat( Shader.PropertyToID( "_EmissionMultiplier" ), s.emissionMultiplier );
            strokeMaterial.SetFloat( PushID, s.outlinePush );
        }

        public void Activate()
        {
            fadeTimer = fadeDuration;
            isHighlighted = true;
            infoTag?.Show();
        }

        private void Update()
        {
            if( !isHighlighted ) return;

            fadeTimer -= Time.deltaTime;

            var color = new Color( EffectiveColor.r, EffectiveColor.g,
                EffectiveColor.b, FadeProgress );
            fillMaterial.SetColor( ColorID, color );
            strokeMaterial.SetColor( ColorID, color );

            if( fadeTimer <= 0f )
            {
                isHighlighted = false;
                infoTag?.Hide();
            }
        }

        private void OnDestroy()
        {
            foreach( var r in renderers )
                GhostScanPass.Unregister( r );

            Destroy( fillMaterial );
            Destroy( strokeMaterial );

            if( infoTag != null )
                Destroy( infoTag.gameObject );
        }
    }
}