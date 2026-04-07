using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace Tooling.Gates
{
    [ CreateAssetMenu( fileName = "NewGateConfig", menuName = "Scriptable Objects/Configs/GateConfig" ) ]
    public class GateConfig : SerializedScriptableObject
    {
        [ Title( "Physical Properties" ) ]
        public bool openByDefault = false;

        [ MinValue( 0.01f ), SuffixLabel( "seconds" ) ]
        public float openSpeed = 1.0f;

        [ MinValue( 0.01f ), SuffixLabel( "seconds" ) ]
        public float closeSpeed = 1.0f;

        [ Title( "Gate Behaviour" ) ]
        [ OdinSerialize ]
        [ HideLabel ]
        public GateBehaviour gateBehaviour;
    }
}