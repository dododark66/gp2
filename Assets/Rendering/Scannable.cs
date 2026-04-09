using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace Rendering
{
    public class Scannable : MonoBehaviour
    {
        [ Title( "Visuals" ) ]
        public Color lightUpColor;

        [ FormerlySerializedAs( "FadeDuration" ) ]
        [ SuffixLabel( "Seconds" ) ]
        public float fadeDuration = 5f;

        public bool hasTag;

        [ ShowIf( "hasTag" ) ]
        public string tagName;

        [ ShowIf( "hasTag" ) ]
        public string tagSubtext;

        private float fadeTimer;
        private bool isHighlighted;
        private ScanInfoTag infoTag;

        public bool IsHighlighted => isHighlighted;
        public float FadeProgress => Mathf.Clamp01( fadeTimer / fadeDuration );

        private void Awake()
        {
            if( hasTag )
                infoTag = ScanInfoTag.Create( this );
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
            if( fadeTimer <= 0f )
            {
                isHighlighted = false;
                infoTag?.Hide();
            }
        }

        private void OnDestroy()
        {
            if( infoTag != null )
                Destroy( infoTag.gameObject );
        }
    }
}