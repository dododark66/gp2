using System.Collections.Generic;
using FMODUnity;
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
        [ Range( 0.0f, 1f ), SuffixLabel( "Contact normal threshold" ) ]
        public float jamNormalThreshold = 0.75f;

        private readonly HashSet<GameObject> _jammedHalves = new();
        private float _jamTimer;

        private Animator _animator;
        private static readonly int NormalizedTimeHash = Animator.StringToHash( "OpenCloseBlend" );
        private static readonly int ReactTriggerHash = Animator.StringToHash( "TriggerReact" );

        private float _currentNormalizedTime;
        private bool _isSignaledToOpen;

        private StudioEventEmitter Open;
        private StudioEventEmitter Close;

        private void Start()
        {
            _animator = GetComponent<Animator>();
            if( gateConfig == null ) return;
            _currentNormalizedTime = gateConfig.openByDefault ? 0.5f : 0f;
            _animator.SetFloat( NormalizedTimeHash, _currentNormalizedTime );
            Open = AudioManager.Instance.CreateEventEmitter( FMODEvents.Instance.m_gateOpen, gameObject );
            Close = AudioManager.Instance.CreateEventEmitter( FMODEvents.Instance.m_gateClose, gameObject );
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

            if( _jammedHalves.Count >= 2 )
                _jamTimer += Time.deltaTime;
            else
                _jamTimer = 0f;

            var isJammed = _jamTimer >= jamDelay && _currentNormalizedTime is > 0f and < 1f;

            float targetTime;
            float travelSpeed;

            if( shouldBeOpen )
            {
                Close.Stop();
                if( _currentNormalizedTime >= 1f )
                    _currentNormalizedTime = 0f;

                targetTime = 0.5f;
                travelSpeed = 0.5f / Mathf.Max( gateConfig.openSpeed, 0.001f );
                if( !Open.IsPlaying() && _currentNormalizedTime != 0.5f )
                {
                    Open.Play();
                }
            }
            else
            {
                Open.Stop();
                targetTime = _currentNormalizedTime < 0.5f ? 0f : 1f;
                travelSpeed = isJammed ? 0f : 0.5f / Mathf.Max( gateConfig.closeSpeed, 0.001f );//very good plz work
                if( !Close.IsPlaying() && _currentNormalizedTime is > 0 and < 1 )
                {
                    Close.Play();
                }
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