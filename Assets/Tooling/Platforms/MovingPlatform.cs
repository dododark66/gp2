using Sirenix.OdinInspector;
using Tooling.SignalLogic.SignalTypes;
using Sirenix.Serialization;
using UnityEngine.Splines;

namespace Tooling.Platforms
{
    public class MovingPlatform : SignalReceiver
    {
        [ Title( "Configuration" ) ]
        [ Required( "Specify a behaviour type for this platform" ) ]
        [ OdinSerialize ]
        public PlatformBehaviour behaviour;

        [ OdinSerialize ]
        [ BoxGroup( nameof(MovingPlatform) + "/MoveValues" ) ]
        [ MinValue( 0f ), SuffixLabel( "Time before speed reached" ) ]
        public float acceleration;

        [ BoxGroup( nameof(MovingPlatform) + "/MoveValues" ) ]
        [ MinValue( 0f ), SuffixLabel( "Time before slowing down" ) ]
        public float deceleration;

        [ BoxGroup( nameof(MovingPlatform) + "/MoveValues" ) ]
        [ SuffixLabel( "Traversal speed" ) ]
        public float speed;

        [ Title( "Movement path" ) ]
        [ Required( "Add a movement path for the platform (spline)" ) ]
        public SplineContainer spline;


        protected override void OnSignalUpdate()
        {
        }
    }
}