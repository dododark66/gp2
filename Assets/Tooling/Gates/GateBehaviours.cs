using System;
using Sirenix.OdinInspector;
using Sirenix.Serialization;

namespace Tooling.Gates
{
    [ Serializable ]
    public abstract class GateBehaviour
    {
    }

    [ Serializable ]
    public class TimedGateBehaviour : GateBehaviour
    {
        [ MinValue( 0.1f ), SuffixLabel( "seconds" ) ]
        public float openDuration = 3f;
    }

    [ Serializable ]
    public class MultiSignalGateBehaviour : GateBehaviour
    {
        [ MinValue( 2 ) ]
        public int requiredSignals = 2;

        [ OdinSerialize ]
        [ HideLabel ]
        [ Title( "When threshold is met, behave as:" ) ]
        public GateBehaviour ThenBehaveAs;
    }

    [ Serializable ]
    public class WhileSignaledBehaviour : GateBehaviour
    {
    }

    [ Serializable ]
    public class SignaledOnceBehaviour : GateBehaviour
    {
    }
}