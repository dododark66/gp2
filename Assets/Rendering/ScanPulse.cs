using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rendering
{
    public class ScanPulse : MonoBehaviour
    {
        [ SerializeField ]
        private float maxRadius = 20f;

        [ SerializeField ]
        private float expandSpeed = 8f;

        private float _currentRadius;
        private bool _active = false;
        private Material _waveMaterial;
        private MeshRenderer _renderer;

        private readonly HashSet<ScanGhostEffect> _alreadyActivated = new();

        private static readonly int FadeID = Shader.PropertyToID( "_Fade" );

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _waveMaterial = _renderer.material;
        }

        public void Fire( Vector3 origin )
        {
            transform.position = origin;
            _currentRadius = 0f;
            _active = true;
            _alreadyActivated.Clear();
            _renderer.enabled = true;
        }

        private void Update()
        {
            if( !_active ) return;

            _currentRadius += expandSpeed * Time.deltaTime;
            transform.localScale = Vector3.one * (_currentRadius * 2f);
            var fade = 1f - Mathf.Clamp01( (_currentRadius - maxRadius * 0.7f) / (maxRadius * 0.3f) );
            _waveMaterial.SetFloat( FadeID, fade );

            var ghosts = FindObjectsByType<ScanGhostEffect>( FindObjectsInactive.Include );
            foreach( var ghost in ghosts )
            {
                if( _alreadyActivated.Contains( ghost ) ) continue;
                var distance = Vector3.Distance( transform.position, ghost.transform.position );
                if( !(distance <= _currentRadius) ) continue;
                ghost.Activate();
                _alreadyActivated.Add( ghost );
            }

            if( _currentRadius >= maxRadius )
            {
                _active = false;
                _renderer.enabled = false;
            }
        }
    }
}