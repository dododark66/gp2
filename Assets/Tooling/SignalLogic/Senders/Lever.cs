using Tooling.SignalLogic.SignalTypes;

namespace Tooling.SignalLogic.Senders
{
    public class Lever : SignalSource
    {
        private bool active;

        public void Interact()
        {
            active = !active;
        }

        public override bool Value => active;
    }
}