using Sirenix.OdinInspector;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.Gates
{
    [ RequireComponent( typeof(Animator) ) ]
    public class Gate : SignalReceiver
    {
        [ Title( "Configuration" ) ]
        [ Required( "This gate has no config assigned, drag a GateConfig asset here." ) ]
        [ InlineEditor ]
        public GateConfig gateConfig;

        private Animator _animator;
        private static readonly int NormalizedTimeHash = Animator.StringToHash( "OpenCloseBlend" );
        private static readonly int ReactTriggerHash = Animator.StringToHash( "ReactTrigger" );

        private float _currentNormalizedTime;
        private bool _isSignaledToOpen;

        private void Start()
        {
            _animator = GetComponent<Animator>();
            if( gateConfig == null ) return;
            _currentNormalizedTime = gateConfig.openByDefault ? 0.5f : 0f;
            _animator.SetFloat( NormalizedTimeHash, _currentNormalizedTime );
        }
        
        private bool EvaluateBehaviour( GateBehaviour behaviour ) => behaviour switch
        {
            WhileSignaledBehaviour => AnyActive,
            SignaledOnceBehaviour => AnyActive,
            TimedGateBehaviour => AnyActive,
            null => false,
            _ => false
        };

        public void DoorReact()
        {
            _animator?.SetTrigger( ReactTriggerHash );
        }

        protected override void OnSignalUpdate()
        {
            if( gateConfig?.gateBehaviour == null ) return;

            _isSignaledToOpen = gateConfig.gateBehaviour switch
            {
                WhileSignaledBehaviour => AnyActive,
                SignaledOnceBehaviour => AnyActive,
                TimedGateBehaviour => AnyActive,
                MultiSignalGateBehaviour multi => ActiveInputCount >= multi.requiredSignals
                                                  && EvaluateBehaviour( multi.ThenBehaveAs ),
                _ => false
            };
        }

        private void Update()
        {
            if( gateConfig == null ) return;

            var shouldBeOpen = gateConfig.openByDefault ? !_isSignaledToOpen : _isSignaledToOpen;

            float targetTime;
            float travelSpeed;

            if( shouldBeOpen )
            {
                if( _currentNormalizedTime >= 1f )
                    _currentNormalizedTime = 0f;

                targetTime = 0.5f;
                travelSpeed = 0.5f / Mathf.Max( gateConfig.openSpeed, 0.001f );
            }
            else
            {
                targetTime = _currentNormalizedTime < 0.5f ? 0f : 1f;
                travelSpeed = 0.5f / Mathf.Max( gateConfig.closeSpeed, 0.001f );
            }

            _currentNormalizedTime = Mathf.MoveTowards( _currentNormalizedTime, targetTime, travelSpeed * Time.deltaTime );
            _animator.SetFloat( NormalizedTimeHash, _currentNormalizedTime );
        }
    }
}