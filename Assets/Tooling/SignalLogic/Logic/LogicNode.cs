using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.SignalLogic.Logic
{
    public class LogicNode : SignalSource
    {
        [ Title( "Input Sockets" ) ]
        [ SerializeField ]
        [ ListDrawerSettings( ShowFoldout = true, ShowItemCount = true ) ]
        private List<SignalSource> _inputs = new();

        [ Title( "Logic Operation" ) ]
        [ OdinSerialize ]
        [ HideLabel ]
        public LogicOperation LogicOperation;

        private int ActiveInputs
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

        public override bool Value
            => LogicOperation is not null && LogicOperation.Evaluate( ActiveInputs, _inputs.Count );

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if( !SignalDebugSettings.ShowSignalGraph ) return;
            DrawUtility.DrawCube( transform.position, Vector3.one * 0.3f, Value ? Color.green : Color.red );
            if( _inputs == null ) return;
            foreach( var input in _inputs )
            {
                if( input == null ) continue;
                var color = input.Value ? Color.green : Color.red;
                DrawUtility.DrawLine( input.transform.position, transform.position, color );
                DrawUtility.DrawFlowIndicator( input.transform.position, transform.position, color );
            }
        }
#endif
    }
}