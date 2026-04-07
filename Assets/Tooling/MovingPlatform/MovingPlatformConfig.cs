using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace Tooling.MovingPlatform
{
    [ CreateAssetMenu( fileName = "NewPlatformConfig", menuName = "Scriptable Objects/Configs/PlatformConfig" ) ]
    public class MovingPlatformConfig : SerializedScriptableObject
    {
        [ Title( "Behaviour" ) ]
        [ Required( "Specify a behaviour type for this platform" ) ]
        [ OdinSerialize ]
        public PlatformBehaviour Behaviour;

        [ BoxGroup( "Movement Values" ) ]
        [ MinMaxSlider( 0.1f, 5f, showFields: true ) ]
        [ Tooltip( "X = Time to reach speed, Y = Time to full stop" ) ]
        public Vector2 startStopTiming = new(0.5f, 0.5f);

        

        [ BoxGroup( "Movement Values" ) ]
        [ Range( 0.1f, 10f ), SuffixLabel( "Meters per second" ) ]
        public float speed = 0.1f;

        [ BoxGroup( "Movement Values" ) ]
        [ HideIf( "@Behaviour is SignaledOnceBehaviour" ) ]
        [ HideLabel, SuffixLabel( "Reverse traversal direction on end of spline" ) ]
        public bool shouldPingPong = false;

        [ ShowIf( "shouldPingPong" ) ]
        [ BoxGroup( "Movement Values" ) ]
        [ HideLabel ]
        [ SuffixLabel( "Time to wait before reversing traversal direction" ) ]
        public float pingPongTime = 0f;
    }
}