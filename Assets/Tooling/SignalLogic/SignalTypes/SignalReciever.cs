using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Tooling.SignalLogic.SignalTypes
{
    public abstract class SignalReceiver : SerializedMonoBehaviour
    {
        [ Title( "Input Sockets" ) ]
        [ SerializeField ]
        [ Required ]
        [ ListDrawerSettings( ShowFoldout = true, ShowItemCount = true ) ]
        private List<SignalSource> _inputs = new();

        public IReadOnlyList<SignalSource> Inputs => _inputs;

        protected int ActiveInputCount
        {
            get
            {
                var count = 0;
                foreach( var input in _inputs )
                    if( input is not null && input.Value )
                        count++;
                return count;
            }
        }

        protected bool AnyActive => ActiveInputCount > 0;
        protected bool AllActive => ActiveInputCount == _inputs.Count;

        protected abstract void OnSignalUpdate();

        private void FixedUpdate() => OnSignalUpdate();

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if( !SignalDebugSettings.ShowSignalGraph ) return;
            if( _inputs is null ) return;
            foreach( var input in _inputs )
            {
                if( input is null ) continue;

                var color = input.Value ? Color.green : Color.red;
                DrawUtility.DrawLine( input.transform.position, transform.position, color );
                DrawUtility.DrawFlowIndicator( input.transform.position, transform.position, color );
            }
        }
#endif
    }
}