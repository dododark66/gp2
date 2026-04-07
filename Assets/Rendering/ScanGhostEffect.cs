using System;
using UnityEngine;

namespace Rendering
{
    public class ScanGhostEffect : MonoBehaviour
    {
        [ SerializeField ]
        private float fadeDuration = 3f;

        [ SerializeField ]
        private Color scanColor = new(0f, 0.9f, 1f, 1f);

        private Renderer[] _renderers;
        private Material _ghostMaterial;
        private float _fade = 0f;
        private bool _active;

        private static readonly int FadeID = Shader.PropertyToID( "_Fade" );
        private static readonly int scanColorID = Shader.PropertyToID( "_ScanColor" );

        private void Awake()
        {
            _renderers = GetComponentsInChildren<Renderer>();
            _ghostMaterial = new Material( Shader.Find( "aaa" ) );
            _ghostMaterial.SetColor( scanColorID, scanColor );
        }

        public void Activate()
        {
            _fade = 1f;
            _active = true;
            foreach( var r in _renderers )
                GhostScanPass.Register( r, _ghostMaterial );
        }
        
        private void Deactivate()
        {
            _active = false;
            foreach (var r in _renderers)
                GhostScanPass.Unregister(r);
        }

        private void Update()
        {
            if (!_active) return;

            _fade -= Time.deltaTime / fadeDuration;
            _ghostMaterial.SetFloat(FadeID, _fade);

            if (_fade <= 0f)
            {
                _fade = 0f;
                Deactivate();
            }
        }

        private void OnDestroy()
        {
            Destroy( _ghostMaterial );
        }
    }
}