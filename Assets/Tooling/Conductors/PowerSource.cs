using System;
using FMODUnity;
using UnityEngine;

namespace Tooling.Conductors
{
    [ RequireComponent( typeof(Conductor) ) ]
    public class PowerSource : MonoBehaviour
    {
        public bool shouldHum;
        
        private Conductor _conductor;
        
        private StudioEventEmitter Enabled;
        private StudioEventEmitter Disabled;

        private void Awake()
        {
            _conductor = GetComponent<Conductor>();
        }

        private void OnEnable()
        {
            ElectricityManager.Instance.RegisterPowerSource( this );
        }

        private void Start()
        {
            if( shouldHum )
            {
                Enabled = AudioManager.Instance.CreateEventEmitter( FMODEvents.Instance.m_circuitryEnabled, gameObject );
                Disabled = AudioManager.Instance.CreateEventEmitter( FMODEvents.Instance.m_circuitryDisabled, gameObject );
                Enabled.EventPlayTrigger = EmitterGameEvent.TriggerEnter;
                Enabled.EventStopTrigger = EmitterGameEvent.TriggerExit;
                Disabled.EventPlayTrigger = EmitterGameEvent.TriggerExit;
                Disabled.EventStopTrigger = EmitterGameEvent.TriggerEnter;
                Enabled.CollisionTag = "Grabbable";
                Disabled.CollisionTag = "Grabbable";
                AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_circuitryHum, transform.position );
            }
        }

        private void OnDisable()
        {
            ElectricityManager.Instance.UnregisterPowerSource( this );
        }

        public Conductor Conductor => _conductor;
    }
}