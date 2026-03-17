using System;
using Sirenix.OdinInspector;
using Tooling.Interactable;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.SignalLogic.Senders
{
    public class Button : SignalSource, IInteractable
    {
        [ Title( "Button Behaviour" ) ]
        [ SerializeField ]
        [ MinValue( 0.1f ), SuffixLabel( "seconds" ) ]
        public float activeTime;

        public override bool Value => _buttonPressed;

        private float _internalTime;
        private bool _buttonPressed;

        private void Update()
        {
            if( !_buttonPressed ) return;
            _internalTime -= Time.deltaTime;
            if( _internalTime <= 0 )
                _buttonPressed = false;
        }

        public void Interact()
        {
            _internalTime = activeTime;
            _buttonPressed = true;
        }
    }
}