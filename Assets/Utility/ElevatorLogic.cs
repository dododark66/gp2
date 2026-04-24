using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Utility
{
    [ RequireComponent( typeof(Animator) ) ]
    public class ElevatorLogic : SignalReceiver
    {
        [ SerializeField ]
        private float openSpeed = 1f;

        [ SerializeField ]
        private float closeSpeed = 1f;

        private static readonly int ElevOpenCloseHash = Animator.StringToHash( "Elev_OpenClose" );

        private Animator animator;
        private bool isOpen;
        private float currentValue;
        
        public void ForceOpen() => isOpen = true;
        public void ForceClose() => isOpen = false;

        private void Start()
        {
            animator = GetComponent<Animator>();
        }

        protected override void OnSignalUpdate()
        {
            isOpen = AnyActive;
        }

        private void Update()
        {
            var target = isOpen ? 1f : 0f;
            var speed = isOpen ? openSpeed : closeSpeed;
            currentValue = Mathf.MoveTowards( currentValue, target, speed * Time.deltaTime );
            animator.SetFloat( ElevOpenCloseHash, currentValue );
        }
    }
}