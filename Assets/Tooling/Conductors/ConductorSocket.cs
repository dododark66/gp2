using Sirenix.OdinInspector;
using Tooling.Conductors;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.Conductors
{
    [ RequireComponent( typeof(Conductor) ) ]
    public class ConductorSocket : SignalSource
    {
        private Conductor _conductor;

        private void Awake() => _conductor = GetComponent<Conductor>();

        public override bool Value => _conductor is not null && _conductor.IsPowered;

#if UNITY_EDITOR
        protected override Color ActiveGizmoColor => Color.softYellow;
        protected override Color InactiveGizmoColor => Color.cyan;
#endif
    }
}