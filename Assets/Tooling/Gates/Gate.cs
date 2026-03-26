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
            _animator.SetBool( OpenAnimator, gateConfig != null && gateConfig.openByDefault );
            if( gateConfig == null ) return;
            var openClipDuration = GetClipDuration( "Open" );
            var closeClipDuration = GetClipDuration( "Close" );

            _animator.SetFloat( OpenSpeed, openClipDuration / gateConfig.openSpeed );
            _animator.SetFloat( CloseSpeed, closeClipDuration / gateConfig.openSpeed );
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
            
            if(gateConfig.openByDefault)
                shouldOpen = !shouldOpen;

            _animator.SetBool( OpenAnimator, shouldOpen );
        }

        private float GetClipDuration( string clipName )
        {
            foreach( var clip in _animator.runtimeAnimatorController.animationClips )
                if( clip.name == clipName )
                    return clip.length;
            return 0f;
        }
    }
}