using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.SignalLogic.Senders
{
    public class TriggerSignalSource : SignalSource
    {
        [ SerializeField ]
        private string targetTag = "Player";

        private bool triggered;

        public override bool Value => triggered;

        private void OnTriggerEnter( Collider other )
        {
            if( !other.CompareTag( targetTag ) ) return;
            triggered = true;
        }

        public void Reset() => triggered = false;
    }
}