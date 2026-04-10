using Sirenix.OdinInspector;
using UnityEngine;

namespace Rendering
{
    [ CreateAssetMenu( fileName = "ScanTagConfig", menuName = "Scriptable Objects/Configs/New Scan-Tag config" ) ]
    public class ScanTagSettings : ScriptableObject
    {
        [ Title( "Visuals" ) ]
        public Color lightUpColor = new(0f, 0.9f, 1f, 1f);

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
    }
}