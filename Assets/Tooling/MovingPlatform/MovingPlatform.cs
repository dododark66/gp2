using System;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Tooling.SignalLogic.SignalTypes;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace Tooling.MovingPlatform
{
    public class MovingPlatform : SignalReceiver
    {
        [ Title( "Configuration" ) ]
        [ Required( "Specify a behaviour type for this platform" ) ]
        [ OdinSerialize ]
        public PlatformBehaviour Behaviour;


        [ BoxGroup( "Movement Values" ) ]
        [ Range( 0.1f, 3f ), SuffixLabel( "multiplier" ) ]
        public float acceleration;

        [ BoxGroup( "Movement Values" ) ]
        [ Range( 0.1f, 3f ), SuffixLabel( "multiplier" ) ]
        public float deceleration;

        [ BoxGroup( "Movement Values" ) ]
        [ Range( 0.1f, 1f ) ]
        public float speed;

        [ BoxGroup( "Movement Values" ) ]
        [ HideLabel, SuffixLabel( "Reverse traversal direction on end of spline" ) ]
        public bool shouldPingPong = false;

        [ Title( "Movement path" ) ]
        [ Required( "Add a movement path for the platform (spline)" ) ]
        public SplineContainer spline;

        private float _currentT;
        private float _currentSpeed;
        private bool _wasActive;
        private int _targetKnot;
        private bool _signaledForward = true;

        private void OnValidate()
        {
            SnapToClosest();
        }

        private void SnapToClosest()
        {
            if( spline == null || spline.Spline is not { Count: > 0 } ) return;
            var localPos = spline.transform.InverseTransformPoint( transform.position );
            SplineUtility.GetNearestPoint( spline.Spline, localPos
                , out float3 nearestPoint
                , out float nearestT );
            _currentT = nearestT;

            _targetKnot = Mathf.FloorToInt( _currentT * (spline.Spline.Count - 1) );

            transform.position = spline.transform.TransformPoint( nearestPoint );
        }

        protected override void OnSignalUpdate()
        {
            if( !spline || spline.Spline.Count < 2 ) return;

            var risingEdge = AnyActive && !_wasActive;

            switch( Behaviour )
            {
                case WhileSignaledBehaviour persistent:
                {
                    if( AnyActive )
                    {
                        _currentSpeed = Mathf.MoveTowards( _currentSpeed
                            , persistent.movingForward ? speed : -speed
                            , acceleration * Time.deltaTime );
                    }
                    else
                    {
                        switch( persistent.onSignalLoss )
                        {
                            case WhileSignaledBehaviour.OnSignalLoss.Hold:
                                _currentSpeed = Mathf.MoveTowards( _currentSpeed
                                    , 0f
                                    , deceleration * Time.deltaTime );
                                if( risingEdge )
                                    persistent.movingForward = !persistent.movingForward;
                                break;

                            case WhileSignaledBehaviour.OnSignalLoss.Retreat:
                                if( spline.Spline.Closed ) break; // Disallowed on closed splines
                                _currentSpeed = Mathf.MoveTowards( _currentSpeed
                                    , -speed
                                    , deceleration * Time.deltaTime );
                                break;
                            default: break;
                        }
                    }

                    _currentT = Mathf.Clamp01( _currentT + _currentSpeed * Time.deltaTime );
                    if( spline.Spline.Closed )
                    {
                        if( _currentT >= 1f ) _currentT = 0f;
                        else if( _currentT <= 0f ) _currentT = 1f;
                    }
                    else
                    {
                        if( _currentT is >= 1f or <= 0f )
                        {
                            _currentT = Mathf.Clamp01( _currentT );
                            persistent.movingForward = !persistent.movingForward;
                            _currentSpeed = 0f;
                        }
                    }

                    break;
                }
                case SignaledOnceBehaviour:
                {
                    if( risingEdge )
                    {
                        if( _signaledForward )
                        {
                            _targetKnot++;
                            if( _targetKnot >= spline.Spline.Count - 1 )
                            {
                                _targetKnot = spline.Spline.Count - 1;
                                _signaledForward = false;
                            }
                        }
                        else
                        {
                            _targetKnot--;
                            if( _targetKnot <= 0 )
                            {
                                _targetKnot = 0;
                                _signaledForward = true;
                            }
                        }
                    }

                    var targetT = ( float ) _targetKnot / (spline.Spline.Count - 1);
                    var movingToward = _signaledForward ? _currentT < targetT : _currentT > targetT;

                    if( movingToward )
                    {
                        _currentSpeed = Mathf.MoveTowards( _currentSpeed
                            , _signaledForward ? speed : -speed
                            , acceleration * Time.deltaTime );

                        float nextT = _currentT + _currentSpeed * Time.deltaTime;
                        if( _signaledForward ? nextT >= targetT : nextT <= targetT )
                        {
                            _currentT = targetT;
                            _currentSpeed = 0f;
                        }
                        else
                        {
                            _currentT = nextT;
                        }
                    }
                    else
                    {
                        _currentSpeed = Mathf.MoveTowards( _currentSpeed
                            , 0f
                            , deceleration * Time.deltaTime );
                        _currentT = Mathf.Clamp01( _currentT + _currentSpeed * Time.deltaTime );
                    }

                    break;
                }
                default: break;
            }

            transform.position = spline.EvaluatePosition( _currentT );

            _wasActive = AnyActive;
        }
    }
}