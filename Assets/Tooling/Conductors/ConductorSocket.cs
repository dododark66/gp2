using System;
using System.Collections.Generic;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.Conductors
{
    [ RequireComponent( typeof(Conductor), typeof(Collider) ) ]
    public class ConductorSocket : SignalSource
    {
        private readonly HashSet<Conductor> _touching = new();

        public override bool Value
        {
            get
            {
                foreach( var conductor in _touching )
                    if( conductor is not null && conductor.IsPowered )
                        return true;
                return false;
            }
        }

        private void OnTriggerStay( Collider other )
        {
            if( other.TryGetComponent<Conductor>( out var conductor ) )
                _touching.Add( conductor );
        }

        private void OnTriggerExit( Collider other )
        {
            if( other.TryGetComponent<Conductor>( out var conductor ) )
                _touching.Remove( conductor );
        }

        private void OnDisable()
        {
            _touching.Clear();
        }


#if UNITY_EDITOR
        protected override Color ActiveGizmoColor => Color.softYellow;
        protected override Color InactiveGizmoColor => Color.cyan;
#endif
    }
}