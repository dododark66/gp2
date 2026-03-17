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

        public Conductor Conductor => _conductor;
    }
}