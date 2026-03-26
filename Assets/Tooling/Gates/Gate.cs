using Sirenix.OdinInspector;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tooling.Gates
{
    public class Gate : SignalReceiver
    {
        [ Title( "Configuration" ) ]
        [ Required( "This gate has no config assigned, drag a GateConfig asset here." ) ]
        [ InlineEditor ]
        public GateConfig gateConfig;

        [ Title( "Movement" ) ]
        [ SerializeField ]
        private Vector3 openTo;

        [ SerializeField ]
        private float moveSpeed = 2f;

        private Vector3 _closedPosition;
        private Vector3 _openPosition;

        private void Start()
        {
            _closedPosition = transform.position;
            _openPosition = _closedPosition + openTo;
        }

        private bool EvaluateBehaviour( GateBehaviour behaviour ) => behaviour switch
        {
            WhileSignaledBehaviour => AnyActive,
            SignaledOnceBehaviour => AnyActive,
            TimedGateBehaviour => AnyActive,
            null => false,
            _ => false
        };

        protected override void OnSignalUpdate()
        {
            if( gateConfig?.gateBehaviour == null ) return;

            var shouldOpen = gateConfig.gateBehaviour switch
            {
                WhileSignaledBehaviour => AnyActive,
                SignaledOnceBehaviour => AnyActive,
                TimedGateBehaviour => AnyActive,
                MultiSignalGateBehaviour multi => ActiveInputCount >= multi.requiredSignals
                                                  && EvaluateBehaviour( multi.ThenBehaveAs ),
                _ => false
            };

            var targetPos = shouldOpen ? _openPosition : _closedPosition;
            transform.position = Vector3.Lerp( transform.position, targetPos, Time.deltaTime * moveSpeed );
        }
    }
}