using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Tooling.SignalLogic.SignalTypes
{
    public abstract class SignalReceiver : MonoBehaviour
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

        private void Update() => OnSignalUpdate();

#if UNITY_EDITOR
        private void DrawFlowIndicator( Vector3 from, Vector3 to )
        {
            var t = Mathf.Repeat( Time.realtimeSinceStartup * 0.5f, 1f );
            var dotPosition = Vector3.Lerp( from, to, t );
            Gizmos.DrawSphere( dotPosition, 0.05f );
        }

        private void OnDrawGizmos()
        {
            if( !SignalDebugSettings.ShowSignalGraph ) return;
            if( _inputs is null ) return;
            foreach( var input in _inputs )
            {
                if( input is null ) continue;

                Gizmos.color = input.Value ? Color.green : Color.red;
                Gizmos.DrawLine( input.transform.position, transform.position );
                DrawFlowIndicator( input.transform.position, transform.position );
            }
        }
#endif
    }
}