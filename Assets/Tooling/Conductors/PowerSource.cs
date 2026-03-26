using System;
using UnityEngine;

namespace Tooling.Conductors
{
    [ RequireComponent( typeof(Conductor) ) ]
    public class PowerSource : MonoBehaviour
    {
        private Conductor _conductor;

        private void OnEnable()
        {
            _conductor = GetComponent<Conductor>();
            ElectricityManager.Instance.RegisterPowerSource( this );
        }

        private void OnDisable()
        {
            ElectricityManager.Instance.UnregisterPowerSource( this );
        }

        public Conductor Conductor => _conductor;
    }
}