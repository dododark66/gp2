using Tooling.Interactable;
using Tooling.SignalLogic.SignalTypes;
using UnityEngine;

namespace Tooling.SignalLogic.Senders
{
    public class Lever : SignalSource, IInteractable
    {
        private bool active;

        public override bool Value => active;

        public void Interact()
        {
            active = !active;
        }
    }
}