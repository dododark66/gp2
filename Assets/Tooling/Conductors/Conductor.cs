using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tooling.Conductors
{
    public class Conductor : MonoBehaviour
    {
        public bool IsPowered { get; private set; }

        private readonly HashSet<Conductor> _touching = new();

        public IReadOnlyCollection<Conductor> Touching => _touching;

        public void SetPowered( bool powered ) => IsPowered = powered;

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

        private void OnDisable()
        {
            _touching.Clear();
            IsPowered = false;
        }
    }
}