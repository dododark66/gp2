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
        protected virtual Color ActiveGizmoColor => Color.green;
        protected virtual Color InactiveGizmoColor => Color.red;

        private void OnDrawGizmos()
        {
            if( !SignalDebugSettings.ShowSignalGraph ) return;

            var color = Value ? ActiveGizmoColor : InactiveGizmoColor;
            DrawUtility.DrawSphere( transform.position, 0.2f, color );
        }
#endif
    }
}