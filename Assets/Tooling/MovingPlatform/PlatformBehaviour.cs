using System;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace Tooling.MovingPlatform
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

        [ HideInInspector ]
        public bool movingForward;
    }

    [ Serializable ]
    public class SignaledOnceBehaviour : PlatformBehaviour
    {
    }
}