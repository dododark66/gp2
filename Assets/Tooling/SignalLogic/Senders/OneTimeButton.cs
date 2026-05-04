using Interactable;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.SignalLogic.Senders
{
    public class OneTimeButton : SignalSource, IInteractable
    {
        private bool pressed;

        public override bool Value => pressed;

        public void Interact()
        {
            if( pressed ) return;
            pressed = true;
            Debug.Log( "Button pressed!" );
            AudioManager.Instance.PlayOneShot( FMODEvents.Instance.m_button, transform.position );
        }
    }
}