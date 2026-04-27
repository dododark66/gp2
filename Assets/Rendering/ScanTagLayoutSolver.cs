using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Rendering
{
    public class ScanTagLayoutSolver : Singleton<ScanTagLayoutSolver>
    {
        private readonly List<ScanInfoTag> activeTags = new();
        private readonly List<List<ScanInfoTag>> clusters = new();

        [ Title( "Config" ) ]
        [ SerializeField ]
        private float slideSpeed = 8f;

        [ SerializeField ]
        private float padding = 15f;

        [ SerializeField ]
        private float stiffness = 0.3f;

        [ SerializeField ]
        private int solverIterations = 12;

        private float clusterRebuildTimer = 0f;

        [ SerializeField ]
        private float clusterRebuildInterval = 0.1f; // rebuild at most 10x/sec

        private readonly Dictionary<ScanInfoTag, ScanInfoTag> clusterLeaders = new(); // tag -> its leader

        private readonly Dictionary<ScanInfoTag, bool> clusterFocusStates = new();

        private Camera cam;

        // track which tags are currently clustered to apply hysteresis
        private readonly HashSet<ScanInfoTag> currentlyClustered = new();

        private void Start()
        {
            cam = Camera.main;
        }

        public static void Register( ScanInfoTag tag ) => Instance?.activeTags.Add( tag );

        public static void Unregister( ScanInfoTag tag )
        {
            if( Instance == null ) return;
            Instance.activeTags.Remove( tag );
            Instance.currentlyClustered.Remove( tag );
            Instance.clusterFocusStates.Remove( tag );
            Instance.clusterLeaders.Remove( tag );
        }

        private void LateUpdate()
        {
            var count = activeTags.Count;
            if( count == 0 || cam == null ) return;

            var s = ScanInfoTag.Settings;
            var clusterAnimSpeed = s?.clusterAnimSpeed ?? 6f;
            var focusAngle = s?.focusAngle ?? 15f;
            var focusHysteresis = s?.focusHysteresis ?? 3f;
            var edgePadding = (s?.screenPadding ?? 50f) + 20f;

            var screenPositions = new Vector2[ count ];
            for( var i = 0; i < count; i++ )
                screenPositions[ i ] = activeTags[ i ].GetIdealScreenPosition();

            clusterRebuildTimer -= Time.deltaTime;
            var shouldRebuild = clusterRebuildTimer <= 0f;
            if( shouldRebuild )
            {
                BuildClusters( screenPositions );
                clusterRebuildTimer = clusterRebuildInterval;
            }

            foreach( var cluster in clusters )
            {
                if( cluster.Count == 1 )
                {
                    cluster[ 0 ].SetClusterState( ScanInfoTag.ClusterState.Solo,
                        Vector2.zero, clusterAnimSpeed, true );
                    cluster[ 0 ].SetStackDepth( 1 );
                    continue;
                }

                var centroid = Vector2.zero;
                foreach( var tag in cluster )
                    centroid += tag.IdealScreenPosition;
                centroid /= cluster.Count;

                var centroidWorld = cam.ScreenToWorldPoint(
                    new Vector3( centroid.x, centroid.y, 10f ) );
                var toCentroid = (centroidWorld - cam.transform.position).normalized;
                var angle = Vector3.Angle( cam.transform.forward, toCentroid );

                // find leader — prefer keeping existing leader if still in cluster
                var leaderIndex = 0;
                var minDist = float.MaxValue;
                for( var i = 0; i < cluster.Count; i++ )
                {
                    var d = Vector2.Distance( cluster[ i ].IdealScreenPosition, centroid );
                    if( d >= minDist ) continue;
                    minDist = d;
                    leaderIndex = i;
                }

                // if previous leader is still in this cluster, keep them
                var existingLeader = cluster.Find( t =>
                    clusterLeaders.TryGetValue( t, out var l ) && l == t );
                if( existingLeader != null )
                    leaderIndex = cluster.IndexOf( existingLeader );

                // update leader map for all tags in cluster
                foreach( var t in cluster )
                    clusterLeaders[ t ] = cluster[ leaderIndex ];

                // focus hysteresis per cluster
                var leader = cluster[ leaderIndex ];
                var wasFocused = clusterFocusStates.GetValueOrDefault( leader, false );
                var focusThreshold = wasFocused ? focusAngle + focusHysteresis : focusAngle;
                var isInFocus = angle < focusThreshold;
                clusterFocusStates[ leader ] = isInFocus;

                for( var i = 0; i < cluster.Count; i++ )
                {
                    var state = isInFocus
                        ? i == leaderIndex
                            ? ScanInfoTag.ClusterState.Solo
                            : ScanInfoTag.ClusterState.Member
                        : i == leaderIndex
                            ? ScanInfoTag.ClusterState.Leader
                            : ScanInfoTag.ClusterState.Member;
                    cluster[ i ].SetClusterState( state, centroid, clusterAnimSpeed, isInFocus );
                }

                cluster[ leaderIndex ].SetStackDepth( cluster.Count );
            }

            for( var iteration = 0; iteration < solverIterations; iteration++ )
            {
                for( var i = 0; i < count; i++ )
                {
                    if( activeTags[ i ].CurrentClusterState == ScanInfoTag.ClusterState.Member
                        && !activeTags[ i ].IsClusterExpanded ) continue;

                    for( var j = i + 1; j < count; j++ )
                    {
                        if( activeTags[ j ].CurrentClusterState == ScanInfoTag.ClusterState.Member
                            && !activeTags[ j ].IsClusterExpanded ) continue;

                        var delta = screenPositions[ i ] - screenPositions[ j ];
                        var halfW = (activeTags[ i ].CurrentScreenSize.x + activeTags[ j ].CurrentScreenSize.x) * 0.5f + padding;
                        var halfH = (activeTags[ i ].CurrentScreenSize.y + activeTags[ j ].CurrentScreenSize.y) * 0.5f + padding;
                        var overlapX = halfW - Mathf.Abs( delta.x );
                        var overlapY = halfH - Mathf.Abs( delta.y );

                        if( overlapX <= 0 || overlapY <= 0 ) continue;

                        var wI = screenPositions[ i ].x > screenPositions[ j ].x ? 0.1f : 0.9f;
                        var push = overlapX > halfW * 0.05f
                            ? new Vector2( 0, (screenPositions[ i ].y >= screenPositions[ j ].y ? 1f : -1f) * overlapY )
                            : new Vector2( Mathf.Sign( delta.x ) * overlapX, 0 );

                        screenPositions[ i ] += push * (wI * stiffness);
                        screenPositions[ j ] -= push * ((1f - wI) * stiffness);
                    }
                }

                for( var k = 0; k < count; k++ )
                {
                    screenPositions[ k ].x = Mathf.Clamp( screenPositions[ k ].x, edgePadding, Screen.width - edgePadding );
                    screenPositions[ k ].y = Mathf.Clamp( screenPositions[ k ].y, edgePadding, Screen.height - edgePadding );
                }
            }

            for( var i = 0; i < count; i++ )
                activeTags[ i ].SetTargetScreenPosition( screenPositions[ i ], slideSpeed );
        }

        private void BuildClusters( Vector2[] screenPositions )
        {
            var clusterPixelThreshold = ScanInfoTag.Settings?.clusterPixelThreshold ?? 120f;
            var clusterHysteresis = ScanInfoTag.Settings?.clusterHysteresis ?? 20f;
            var clusterCap = ScanInfoTag.Settings?.clusterCap ?? 5;

            clusters.Clear();
            var assigned = new bool[ activeTags.Count ];

            for( var i = 0; i < activeTags.Count; i++ )
            {
                if( assigned[ i ] ) continue;

                var cluster = new List<ScanInfoTag> { activeTags[ i ] };
                assigned[ i ] = true;

                for( var j = i + 1; j < activeTags.Count; j++ )
                {
                    if( assigned[ j ] || cluster.Count >= clusterCap ) continue;

                    var dist = Vector2.Distance( screenPositions[ i ], screenPositions[ j ] );

                    // use hysteresis — easier to join cluster than to leave it
                    var threshold = currentlyClustered.Contains( activeTags[ j ] )
                        ? clusterPixelThreshold + clusterHysteresis
                        : clusterPixelThreshold;

                    if( dist > threshold ) continue;

                    cluster.Add( activeTags[ j ] );
                    assigned[ j ] = true;
                    currentlyClustered.Add( activeTags[ j ] );
                }

                // if tag ends up solo remove it from clustered set
                if( cluster.Count == 1 )
                    currentlyClustered.Remove( activeTags[ i ] );

                clusters.Add( cluster );
            }
        }
    }
}