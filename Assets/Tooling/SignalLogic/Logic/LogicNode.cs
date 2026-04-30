using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.SignalLogic.Logic
{
    public enum LogicNodeMode
    {
        Operation,
        SRLatch,
    }

    public class LogicNode : SignalSource
    {
        [ Title( "Mode" ) ]
        [ SerializeField, HideLabel, EnumToggleButtons ]
        private LogicNodeMode _mode = LogicNodeMode.Operation;

        [ Title( "Input Sockets" ) ]
        [ SerializeField ]
        [ ListDrawerSettings( ShowFoldout = true, ShowItemCount = true ) ]
        [ ShowIf( nameof(_mode), LogicNodeMode.Operation ) ]
        private List<SignalSource> _inputs = new();

        [ Title( "Logic Operation" ) ]
        [ OdinSerialize ]
        [ HideLabel ]
        [ ShowIf( nameof(_mode), LogicNodeMode.Operation ) ]
        public LogicOperation LogicOperation;

        [ Title( "Set / Reset Inputs" ) ]
        [ SerializeField, ShowIf( nameof(_mode), LogicNodeMode.SRLatch ) ]
        private SignalSource _setInput;

        [ SerializeField, ShowIf( nameof(_mode), LogicNodeMode.SRLatch ) ]
        private SignalSource _resetInput;

        [ SerializeField, ShowIf( nameof(_mode), LogicNodeMode.SRLatch ), ReadOnly ]
        private bool _latchQ;

        private int _lastEvaluatedFrame = -1;
        private bool _cachedValue;

        // Public state reads
        public LogicNodeMode Mode => _mode;
        public SignalSource SetInput => _setInput;
        public SignalSource ResetInput => _resetInput;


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
        {
            get
            {
                var frame = Time.frameCount;
                if( frame == _lastEvaluatedFrame )
                    return _cachedValue;

                _cachedValue = _mode switch
                {
                    LogicNodeMode.Operation => EvaluateOperation(),
                    LogicNodeMode.SRLatch => EvaluateLatch(),
                    _ => false,
                };
                _lastEvaluatedFrame = frame;
                return _cachedValue;
            }
        }

        private bool EvaluateOperation()
            => LogicOperation is not null
               && LogicOperation.Evaluate( ActiveInputs, _inputs.Count );

        private bool EvaluateLatch()
        {
            var s = _setInput is not null && _setInput.Value;
            var r = _resetInput is not null && _resetInput.Value;

            _latchQ = s switch
            {
                true when !r => true,
                false when r => false,
                _ => _latchQ
            };

            return _latchQ;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if( !SignalDebugSettings.ShowSignalGraph ) return;

            DrawUtility.DrawCube( transform.position, Vector3.one * 0.3f, Value ? Color.green : Color.red );

            switch( _mode )
            {
                case LogicNodeMode.Operation:
                    DrawOperationGizmos();
                    break;
                case LogicNodeMode.SRLatch:
                    DrawLatchGizmos();
                    break;
            }
        }

        private void DrawOperationGizmos()
        {
            if( _inputs == null ) return;
            foreach( var input in _inputs )
            {
                if( input == null ) continue;
                var color = input.Value ? Color.green : Color.red;
                DrawUtility.DrawLine( input.transform.position, transform.position, color );
                DrawUtility.DrawFlowIndicator( input.transform.position, transform.position, color );
            }
        }

        private void DrawLatchGizmos()
        {
            DrawLatchInputGizmo( _setInput );
            DrawLatchInputGizmo( _resetInput );
        }

        private void DrawLatchInputGizmo( SignalSource input )
        {
            if( input == null ) return;
            var color = input.Value ? Color.green : Color.red;
            DrawUtility.DrawLine( input.transform.position, transform.position, color );
            DrawUtility.DrawFlowIndicator( input.transform.position, transform.position, color );
        }
#endif
    }
}