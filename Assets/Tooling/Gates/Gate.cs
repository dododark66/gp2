using System.Collections;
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
        private static readonly int OpenAnimator = Animator.StringToHash( "Open" );
        private static readonly int ReactAnimator = Animator.StringToHash( "React" );
        private static readonly int OpenSpeed = Animator.StringToHash( "OpenSpeed" );
        private static readonly int CloseSpeed = Animator.StringToHash( "CloseSpeed" );

        private void Start()
        {
            _animator = GetComponent<Animator>();
            if( gateConfig == null ) return;
            _animator.SetFloat( OpenSpeed, gateConfig.openSpeed );
            _animator.SetFloat( CloseSpeed, gateConfig.closeSpeed );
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
            _animator.SetBool( ReactAnimator, true );
            StartCoroutine( ResetDoorReact() );
        }

        private IEnumerator ResetDoorReact()
        {
            yield return null;
            _animator.SetBool( ReactAnimator, false );
        }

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

            _animator.SetBool( OpenAnimator, shouldOpen );
        }
    }
}