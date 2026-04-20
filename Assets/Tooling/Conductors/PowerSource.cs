using System;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace Tooling.Conductors
{
    [ RequireComponent( typeof(Conductor) ) ]
    public class PowerSource : MonoBehaviour
    {
        private Conductor _conductor;
        
        private void Awake()
        {
            _conductor = GetComponent<Conductor>();
        }

        private void OnEnable()
        {
            ElectricityManager.Instance.RegisterPowerSource( this );
        }
        
        private void OnDisable()
        {
            ElectricityManager.Instance.UnregisterPowerSource( this );
        }

        public Conductor Conductor => _conductor;
    }
}