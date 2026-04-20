using Sirenix.OdinInspector;
using UnityEngine;

namespace Rendering
{
    [ RequireComponent( typeof(ScannableVFX) ) ]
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
        private ScannableVFX scannableVFX;

        public bool IsHighlighted => isHighlighted;
        public float FadeProgress => Mathf.Clamp01( fadeTimer / fadeDuration );

        private void Awake()
        {
            scannableVFX = GetComponent<ScannableVFX>();
            if( hasTag )
                infoTag = ScanInfoTag.Create( this );
        }

        public void Activate()
        {
            fadeTimer = fadeDuration;
            isHighlighted = true;
            scannableVFX.Activate();
            infoTag?.Show();
        }

        private void Update()
        {
            if( !isHighlighted ) return;
            fadeTimer -= Time.deltaTime;
            if( fadeTimer > 0f ) return;
            isHighlighted = false;
            scannableVFX.Deactivate();
            infoTag?.Hide();
        }

        private void OnDestroy()
        {
            if( infoTag != null )
                Destroy( infoTag.gameObject );
        }
    }
}