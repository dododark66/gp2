using Sirenix.OdinInspector;
using UnityEngine;

namespace Tooling.SignalLogic.SignalTypes
{
    public abstract class SignalSource : SerializedMonoBehaviour
    {
        public abstract bool Value { get; }

        [ ShowInInspector, ReadOnly ]
        [ LabelText( "Signal Active" ) ]
        private bool DebugValue => Value;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if(!SignalDebugSettings.ShowSignalGraph) return;
            
            Gizmos.color = Value ? Color.green : Color.red;
            Gizmos.DrawSphere( transform.position, 0.2f );
        }
#endif
    }
}