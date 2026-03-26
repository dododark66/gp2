using System;
using System.Collections.Generic;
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
        [ MinMaxSlider( 0.1f, 5f, showFields: true ) ]
        [ Tooltip( "X = Time to reach speed, Y = Time to full stop" ) ]
        public Vector2 startStopTiming = new(0.5f, 0.5f);

        private float AccelTime => startStopTiming.x;
        private float DecelTime => startStopTiming.y;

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

        [ Title( "Movement path" ) ]
        [ BoxGroup( "Spline Config" ) ]
        [ Required( "Add a movement path for the platform (spline)" ) ]
        public SplineContainer spline;

        [ HorizontalGroup( "Spline Config/KnotPosition" ) ]
        [ ValueDropdown( "GetKnotIndices" ) ]
        [ OnValueChanged( "SnapToKnot" ) ]
        public int targetKnotIndex = 0;

        [ HorizontalGroup( "Spline Config/KnotPosition", 0.15f ) ]
        [ Button( "Snap" ) ]
        private void SnapToKnot()
        {
            if( spline == null || spline.Spline.Count == 0 ) return;

            var knot = spline.Spline[ targetKnotIndex ];
            transform.position = spline.transform.TransformPoint( knot.Position );

            float totalLength = spline.Spline.GetLength();
            _currentDistance = (( float ) targetKnotIndex / (spline.Spline.Count - 1) * totalLength);
        }

        private float _currentDistance;
        private float _currentSpeed;
        private float _pingPongTimer;
        private bool _wasActive;
        private bool _isMoving;
        private bool _signaledForward = true;
        private int _targetKnot;
        private int _homeKnotIndex;

        private float _cachedSplineLength;
        private float AccelRate => speed / Mathf.Max( AccelTime, 0.001f );
        private float DecelRate => speed / Mathf.Max( DecelTime, 0.001f );

        private ValueDropdownList<int> GetKnotIndices()
        {
            var list = new ValueDropdownList<int>();

            if( spline == null || spline.Spline.Count == 0 ) return list;

            for( var i = 0; i < spline.Spline.Count; i++ )
            {
                list.Add( $"Knot {i}", i );
            }

            return list;
        }

        private void OnValidate()
        {
            if( spline != null )
                _cachedSplineLength = spline.Spline.GetLength();
            _homeKnotIndex = targetKnotIndex;
            SnapToClosest();
        }

        private void Start()
        {
            if( spline != null )
                _cachedSplineLength = spline.Spline.GetLength();
            _homeKnotIndex = targetKnotIndex;
        }

        private void SnapToClosest()
        {
            if( spline == null || spline.Spline is not { Count: > 0 } ) return;

            var localPos = spline.transform.InverseTransformPoint( transform.position );

            SplineUtility.GetNearestPoint( spline.Spline, localPos, out var nearestPoint, out var nearestT );

            _currentDistance = nearestT * spline.Spline.GetLength();

            _targetKnot = Mathf.FloorToInt( nearestT * (spline.Spline.Count - 1) );

            transform.position = spline.transform.TransformPoint( nearestPoint );
        }

        protected override void OnSignalUpdate()
        {
            if( !spline || spline.Spline.Count < 2 ) return;

            var risingEdge = AnyActive && !_wasActive;
            var fallingEdge = !AnyActive && _wasActive;


            float totalLength = spline.Spline.GetLength();

            switch( Behaviour )
            {
                case WhileSignaledBehaviour whileSignaled:
                {
                    if( _pingPongTimer > 0 )
                    {
                        _pingPongTimer -= Time.deltaTime;
                        _currentSpeed = Mathf.MoveTowards( _currentSpeed, 0f, DecelRate * Time.deltaTime );
                        _currentDistance += _currentSpeed * Time.deltaTime;
                        break;
                    }

                    float targetVelocity = 0f;

                    if( AnyActive )
                    {
                        targetVelocity = whileSignaled.movingForward ? speed : -speed;
                    }
                    else
                    {
                        switch( whileSignaled.onSignalLoss )
                        {
                            case WhileSignaledBehaviour.OnSignalLoss.Hold:
                                targetVelocity = 0f;
                                break;

                            case WhileSignaledBehaviour.OnSignalLoss.Retreat:
                                if( !spline.Spline.Closed )
                                {
                                    int knotSpan = spline.Spline.Count - 1;
                                    float homeT = knotSpan > 0 ? ( float ) _homeKnotIndex / knotSpan : 0f;
                                    float homeDistance = homeT * totalLength;

                                    float distanceToHome = homeDistance - _currentDistance;
                                    float directionToHome = Mathf.Sign( distanceToHome );

                                    float stoppingDistance = (_currentSpeed * _currentSpeed) / (2f * DecelRate);
                                    if( Mathf.Abs( distanceToHome ) <= stoppingDistance )
                                    {
                                        targetVelocity = 0f;
                                    }
                                    else
                                    {
                                        targetVelocity = speed * directionToHome;
                                    }
                                }

                                break;
                            default: break;
                        }
                    }

                    float activeRate = Mathf.Abs( targetVelocity ) > Mathf.Abs( _currentSpeed ) ? AccelRate : DecelRate;
                    _currentSpeed = Mathf.MoveTowards( _currentSpeed, targetVelocity, activeRate * Time.deltaTime );
                    _currentDistance += _currentSpeed * Time.deltaTime;


                    if( whileSignaled.onSignalLoss == WhileSignaledBehaviour.OnSignalLoss.Hold && fallingEdge )
                    {
                        whileSignaled.movingForward = !whileSignaled.movingForward;
                    }

                    if( spline.Spline.Closed )
                    {
                        if( _currentDistance >= totalLength ) _currentDistance -= totalLength;
                        else if( _currentDistance < 0f ) _currentDistance += totalLength;
                    }
                    else
                    {
                        if( _currentDistance >= totalLength || _currentDistance <= 0f )
                        {
                            _currentDistance = Mathf.Clamp( _currentDistance, 0f, totalLength );
                            _currentSpeed = 0f;

                            if( _currentDistance <= 0f &&
                                !AnyActive &&
                                whileSignaled.onSignalLoss == WhileSignaledBehaviour.OnSignalLoss.Retreat )
                            {
                                whileSignaled.movingForward = true;
                            }
                            else if( shouldPingPong && AnyActive )
                            {
                                whileSignaled.movingForward = !whileSignaled.movingForward;
                                _pingPongTimer = pingPongTime;
                            }
                        }
                    }

                    break;
                }
                case SignaledOnceBehaviour:
                {
                    if( risingEdge && !_isMoving )
                    {
                        if( spline.Spline.Closed )
                        {
                            _targetKnot = (_targetKnot + 1) % spline.Spline.Count;
                            _isMoving = true;
                            _signaledForward = true;
                        }
                        else
                        {
                            if( _signaledForward )
                            {
                                if( _targetKnot < spline.Spline.Count - 1 )
                                {
                                    _targetKnot++;
                                    _isMoving = true;
                                }
                                else
                                {
                                    _signaledForward = false;
                                    _targetKnot--;
                                    _isMoving = true;
                                }
                            }
                            else
                            {
                                if( _targetKnot > 0 )
                                {
                                    _targetKnot--;
                                    _isMoving = true;
                                }
                                else
                                {
                                    _signaledForward = true;
                                    _targetKnot++;
                                    _isMoving = true;
                                }
                            }
                        }
                    }

                    if( _isMoving )
                    {
                        int knotSpan = spline.Spline.Closed ? spline.Spline.Count : spline.Spline.Count - 1;
                        float knotTargetT = knotSpan > 0 ? ( float ) _targetKnot / knotSpan : 0f;
                        float targetDistance = knotTargetT * totalLength;

                        float distanceRemaining = targetDistance - _currentDistance;

                        if( spline.Spline.Closed && distanceRemaining < 0f )
                            distanceRemaining += totalLength;

                        float direction = Mathf.Sign( distanceRemaining );

                        float stoppingDistance = (_currentSpeed * _currentSpeed) / (2f * DecelRate);

                        float targetVelocity;
                        if( Mathf.Abs( distanceRemaining ) <= stoppingDistance )
                        {
                            targetVelocity = 0f;
                        }
                        else
                        {
                            targetVelocity = speed * direction;
                        }

                        float rate = Mathf.Abs( targetVelocity ) > Mathf.Abs( _currentSpeed ) ? AccelRate : DecelRate;
                        _currentSpeed = Mathf.MoveTowards( _currentSpeed, targetVelocity, rate * Time.deltaTime );
                        _currentDistance += _currentSpeed * Time.deltaTime;

                        if( spline.Spline.Closed && _currentDistance >= totalLength )
                            _currentDistance -= totalLength;

                        bool arrivedByDistance = Mathf.Abs( distanceRemaining ) < 0.01f;
                        bool arrivedByBraking = _currentSpeed == 0f && Mathf.Abs( distanceRemaining ) < stoppingDistance;

                        if( arrivedByDistance || arrivedByBraking )
                        {
                            _currentDistance = targetDistance;
                            _currentSpeed = 0f;
                            _isMoving = false;
                        }
                    }

                    break;
                }
                default: break;
            }

            float evalT = _currentDistance / totalLength;
            transform.position = spline.EvaluatePosition( evalT );

            _wasActive = AnyActive;
        }
    }
}