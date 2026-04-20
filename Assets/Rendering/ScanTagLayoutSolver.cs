using System.Collections.Generic;
using UnityEngine;

namespace Rendering
{
    public class ScanTagLayoutSolver : Singleton<ScanTagLayoutSolver>
    {
        private readonly List<ScanInfoTag> activeTags = new();

        [ SerializeField ]
        private float slideSpeed = 8f;

        [ SerializeField ]
        private float padding = 15f;

        [ SerializeField ]
        private float stiffness = 0.3f;

        [ SerializeField ]
        private int solverIterations = 12;

        public static void Register( ScanInfoTag tag ) => Instance?.activeTags.Add( tag );
        public static void Unregister( ScanInfoTag tag ) => Instance?.activeTags.Remove( tag );

        private void LateUpdate()
        {
            var count = activeTags.Count;
            if( count == 0 ) return;

            var screenPositions = new Vector2[ count ];
            var idealPositions = new Vector2[ count ];

            for( var i = 0; i < count; i++ )
            {
                idealPositions[ i ] = activeTags[ i ].GetIdealScreenPosition();
                screenPositions[ i ] = idealPositions[ i ];
            }

            var edgePadding = (ScanInfoTag.Settings != null ? ScanInfoTag.Settings.screenPadding : 50f) + 20f;

            for( var iteration = 0; iteration < solverIterations; iteration++ )
            {
                for( var i = 0; i < count; i++ )
                {
                    for( var j = i + 1; j < count; j++ )
                    {
                        var delta = screenPositions[ i ] - screenPositions[ j ];
                        var halfWidth = (activeTags[ i ].CurrentScreenSize.x + activeTags[ j ].CurrentScreenSize.x) * 0.5f +
                                        padding;
                        var halfHeight = (activeTags[ i ].CurrentScreenSize.y + activeTags[ j ].CurrentScreenSize.y) * 0.5f +
                                         padding;
                        var overlapX = halfWidth - Mathf.Abs( delta.x );
                        var overlapY = halfHeight - Mathf.Abs( delta.y );

                        if( overlapX <= 0 || overlapY <= 0 ) continue;

                        var weightI = idealPositions[ i ].x > idealPositions[ j ].x ? 0.1f : 0.9f;
                        var push = overlapX > halfWidth * 0.05f
                            ? new Vector2( 0, (idealPositions[ i ].y >= idealPositions[ j ].y ? 1f : -1f) * overlapY )
                            : new Vector2( Mathf.Sign( delta.x ) * overlapX, 0 );

                        screenPositions[ i ] += push * weightI * stiffness;
                        screenPositions[ j ] -= push * (1f - weightI) * stiffness;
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
    }
}