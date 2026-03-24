using System;
using Sirenix.Serialization;
using Sirenix.OdinInspector;

namespace Tooling.Platforms
{
    [ Serializable ]
    public abstract class PlatformBehaviour
    {
    }

    [ Serializable ]
    public class PersistentSignalBehaviour : PlatformBehaviour
    {
        public enum OnSignalLoss
        {
            Hold,
            Retreat,
        }

        [ OdinSerialize ]
        public OnSignalLoss onSignalLoss;
    }

    [ Serializable ]
    public class SignaledOnceBehaviour : PlatformBehaviour
    {
    }
}