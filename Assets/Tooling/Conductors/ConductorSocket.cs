using System;
using FMODUnity;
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

        private bool prevValue;
        
        private StudioEventEmitter Enabled;
        private StudioEventEmitter Disabled;

        private void Start()
        {
            Enabled = AudioManager.Instance.CreateEventEmitter( FMODEvents.Instance.m_circuitryHum, gameObject );
            Disabled = AudioManager.Instance.CreateEventEmitter( FMODEvents.Instance.m_circuitryDisabled, gameObject );
        }

        private void Update()
        {
            if( prevValue == Value ) return;
            if( Value )
            {
                Disabled.Stop();
                Enabled.Play();
            }
            else
            {
                Enabled.Stop();
                Disabled.Play();
            }

            prevValue = Value;
        }


#if UNITY_EDITOR
        protected override Color ActiveGizmoColor => Color.softYellow;
        protected override Color InactiveGizmoColor => Color.cyan;
#endif
    }
}