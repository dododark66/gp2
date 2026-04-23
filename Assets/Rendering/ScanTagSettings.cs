using Sirenix.OdinInspector;
using UnityEngine;

namespace Rendering
{
    [ CreateAssetMenu( fileName = "ScanTagConfig", menuName = "Scriptable Objects/Configs/New Scan-Tag config" ) ]
    public class ScanTagSettings : ScriptableObject
    {
        [ Title( "Ghost Effect" ) ]
        public Color lightUpColor = new(0f, 0.9f, 1f, 1f);

        public Texture2D bayerTexture;

        [ Range( 0.5f, 5f ) ]
        public float falloffExponent = 3f;

        [ Range( 0f, 1f ) ]
        public float behindDepthColorScale = 0.1f;

        [ Range( 1f, 5f ) ]
        public float emissionMultiplier = 2.5f;

        [ Range( 1f, 20f ), SuffixLabel( "screen pixels" ) ]
        public float outlinePush = 8f;

        [ Title( "Tag Scale" ) ]
        [ MinValue( 0.01f ), MaxValue( 0.3f ), SuffixLabel( "% of screen" ) ]
        public float minTagScreenPercent = 0.05f;

        [ MinValue( 0.01f ), MaxValue( 0.3f ), SuffixLabel( "% of screen" ) ]
        public float maxTagScreenPercent = 0.12f;

        [ MinValue( 0.1f ), SuffixLabel( "meters" ) ]
        public float tagScaleNearDistance = 2f;

        [ MinValue( 1f ), SuffixLabel( "meters" ) ]
        public float tagScaleFarDistance = 30f;

        [ Title( "View Cone" ) ]
        [ MinValue( 10f ), MaxValue( 180f ), SuffixLabel( "degrees" ) ]
        public float maxViewAngle = 60f;

        [ Title( "Layout" ) ]
        [ MinValue( 0f ), SuffixLabel( "pixels" ) ]
        public float screenPadding = 50f;

        [ MinValue( 0f ), SuffixLabel( "seconds" ) ]
        public float slideInSpeed = 4f;

        [ Title( "Tag Clustering" ) ]
        [ MinValue( 0f ), SuffixLabel( "pixels" ) ]
        public float clusterPixelThreshold = 120f;

        [ MinValue( 0f ), SuffixLabel( "pixels" ) ]
        public float clusterHysteresis = 20f;

        [ MinValue( 1 ), MaxValue( 10 ) ]
        public int clusterCap = 5;

        [ MinValue( 1f ), MaxValue( 45f ), SuffixLabel( "degrees" ) ]
        public float focusAngle = 15f;

        [ MinValue( 1f ), MaxValue( 10f ), SuffixLabel( "degrees" ) ]
        public float focusHysteresis = 3f;

        [ MinValue( 1f ), MaxValue( 20f ) ]
        public float clusterAnimSpeed = 6f;

        [ Title( "Tag Visibility" ) ]
        [ MinValue( 0f ), SuffixLabel( "meters" ) ]
        public float maxTagDistance = 15f;
    }
}