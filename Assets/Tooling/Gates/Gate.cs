using System;
using System.Collections.Generic;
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

        [ Title( "Jamming" ) ]
        [ Range( 0.0f, 0.1f ), SuffixLabel( "Seconds" ) ]
        public float jamDelay = 0.05f;

        [ HideLabel ]
        [ Range( 0.5f, 1f ), SuffixLabel( "Contact normal threshold" ) ]
        public float jamNormalThreshold = 0.75f;

        public bool reactWhenJammed;

        [ ShowIf( "reactWhenJammed" ) ]
        [ Range( 1f, 2f ), SuffixLabel( "Seconds cd" ) ]
        public float reactionTimer = 1.5f;
        
        private readonly HashSet<GameObject> _jammedHalves = new();
        private float _jamTimer;
        private float _jamReactionTime;

        private Animator _animator;
        private static readonly int NormalizedTimeHash = Animator.StringToHash( "OpenCloseBlend" );
        private static readonly int ReactTriggerHash = Animator.StringToHash( "TriggerReact" );

        private float _currentNormalizedTime;
        private bool _isSignaledToOpen;

        private void Start()
        {
            _animator = GetComponent<Animator>();
            if( gateConfig == null ) return;
            _currentNormalizedTime = gateConfig.openByDefault ? 0.5f : 0f;
            _animator.SetFloat( NormalizedTimeHash, _currentNormalizedTime );
        }

        public void SetJammedByHalf( GameObject half, bool jammed )
        {
            if( jammed ) _jammedHalves.Add( half );
            else _jammedHalves.Remove( half );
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

        private void Update()
        {
            if( gateConfig == null ) return;

            var shouldBeOpen = gateConfig.openByDefault ? !_isSignaledToOpen : _isSignaledToOpen;

            float targetTime;
            float travelSpeed;

            if( _jammedHalves.Count >= 2 )
            {
                _jamTimer += Time.deltaTime;
                _jamReactionTime += Time.deltaTime;
            }
            else
            {
                _jamTimer = 0f;
                _jamReactionTime = 0f;
            }

            var isJammed = _jamTimer >= jamDelay && _currentNormalizedTime is > 0f and < 1f;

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
                travelSpeed = isJammed ? 0f : 0.5f / Mathf.Max( gateConfig.closeSpeed, 0.001f );
            }

            if( isJammed && reactWhenJammed && _jamReactionTime >= reactionTimer )
            {
                DoorReact();
                _jamReactionTime = 0f;
            }

            _currentNormalizedTime = Mathf.MoveTowards( _currentNormalizedTime, targetTime, travelSpeed * Time.deltaTime );
            _animator.SetFloat( NormalizedTimeHash, _currentNormalizedTime );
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
    }
}