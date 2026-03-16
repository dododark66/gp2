using System;
using Sirenix.OdinInspector;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.SignalLogic.Senders
{
    public class Button : SignalSource
    {
        [ Title( "Button Behaviour" ) ]
        [ SerializeField ]
        [ MinValue( 0.1f ), SuffixLabel( "seconds" ) ]
        public float activeTime;

        public override bool Value => buttonPressed;

        private float internalTime;
        private bool buttonPressed;

        public void Pressed()
        {
            internalTime = activeTime;
            buttonPressed = true;
        }

        private void Update()
        {
            if( buttonPressed )
            {
                internalTime -= Time.deltaTime;
                if( internalTime <= 0 )
                    buttonPressed = false;
            }
        }
    }
}