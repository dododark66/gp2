using System;
using FMOD.Studio;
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
        private StudioEventEmitter Hum;

        private string[] collisionTags = { "Player", "Grabbable" };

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
            
            Enabled = AudioManager.Instance.CreateEventEmitter( FMODEvents.Instance.m_circuitryEnabled, gameObject );
            Disabled = AudioManager.Instance.CreateEventEmitter( FMODEvents.Instance.m_circuitryDisabled, gameObject );
            Hum = AudioManager.Instance.CreateEventEmitter( FMODEvents.Instance.m_circuitryHum, gameObject );
            
        }

        private void OnTriggerEnter( Collider other )
        {
            foreach( var tag in collisionTags )
            {
                if( other.CompareTag( tag ) )
                {
                    Disabled.Stop();
                    Enabled.Play();
                    Hum.Play();
                    break;
                }
            }
        }

        private void OnTriggerExit( Collider other )
        {
            foreach( var tag in collisionTags )
            {
                if( other.CompareTag( tag ) )
                {
                    Enabled.Stop();
                    Hum.Stop();
                    Disabled.Play();
                    break;
                }
            }
        }

        private void OnDisable()
        {
            ElectricityManager.Instance.UnregisterPowerSource( this );
        }

        public Conductor Conductor => _conductor;
    }
}