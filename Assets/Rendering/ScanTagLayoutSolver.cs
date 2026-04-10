using System.Collections.Generic;
using UnityEngine;

namespace Rendering
{
    public class ScanTagLayoutSolver : MonoBehaviour
    {
        private static ScanTagLayoutSolver instance;
        private readonly List<ScanInfoTag> activeTags = new();

        [ SerializeField ]
        private float tagWidth = 300f;

        [ SerializeField ]
        private float tagHeight = 80f;

        [ SerializeField ]
        private float slideSpeed = 8f;

        public static void Register( ScanInfoTag tag ) => instance?.activeTags.Add( tag );
        public static void Unregister( ScanInfoTag tag ) => instance?.activeTags.Remove( tag );

        private void Awake() => instance = this;

        private void LateUpdate()
        {
            if( activeTags.Count == 0 ) return;

            var screenPositions = new Vector2[ activeTags.Count ];
            var idealPositions = new Vector2[ activeTags.Count ];

            for( var i = 0; i < activeTags.Count; i++ )
            {
                idealPositions[ i ] = activeTags[ i ].GetIdealScreenPosition();
                screenPositions[ i ] = idealPositions[ i ];
            }

            float stiffness = 0.3f;
            float padding = 15f; // Gap between boxes

            for( var iteration = 0; iteration < 12; iteration++ )
            {
                for( var i = 0; i < activeTags.Count; i++ )
                {
                    for( var j = i + 1; j < activeTags.Count; j++ )
                    {
                        var tagI = activeTags[ i ];
                        var tagJ = activeTags[ j ];

                        Vector2 delta = screenPositions[ i ] - screenPositions[ j ];

                        // Use the REAL sizes reported by the tags
                        float combinedHalfWidth = (tagI.CurrentScreenSize.x + tagJ.CurrentScreenSize.x) * 0.5f + padding;
                        float combinedHalfHeight = (tagI.CurrentScreenSize.y + tagJ.CurrentScreenSize.y) * 0.5f + padding;

                        float overlapX = combinedHalfWidth - Mathf.Abs( delta.x );
                        float overlapY = combinedHalfHeight - Mathf.Abs( delta.y );

                        if( overlapX > 0 && overlapY > 0 )
                        {
                            float weightI = (idealPositions[ i ].x > idealPositions[ j ].x) ? 0.1f : 0.9f;
                            float weightJ = 1f - weightI;

                            Vector2 push = Vector2.zero;

                            // VERTICAL STACKING FIRST
                            // If they overlap horizontally by even a tiny bit (5%), force them to stack vertically.
                            // This stops them from trying to "slide" past each other horizontally.
                            if( overlapX > combinedHalfWidth * 0.05f )
                            {
                                // Decide up or down based on their original relative positions
                                float dirY = (idealPositions[ i ].y >= idealPositions[ j ].y) ? 1f : -1f;
                                push.y = dirY * overlapY;
                            }
                            else
                            {
                                // Only move horizontally if they are barely touching on the extreme edges
                                push.x = Mathf.Sign( delta.x ) * overlapX;
                            }

                            screenPositions[ i ] += push * weightI * stiffness;
                            screenPositions[ j ] -= push * weightJ * stiffness;
                        }
                    }
                }

                // Screen boundary clamping inside the loop prevents tags from 
                // being pushed off-screen by a stack, which usually causes them to overlap again.
                for( int k = 0; k < screenPositions.Length; k++ )
                {
                    float edge = (ScanInfoTag.Settings != null ? ScanInfoTag.Settings.screenPadding : 50f) + 20f;
                    screenPositions[ k ].x = Mathf.Clamp( screenPositions[ k ].x, edge, Screen.width - edge );
                    screenPositions[ k ].y = Mathf.Clamp( screenPositions[ k ].y, edge, Screen.height - edge );
                }
            }

            for( var i = 0; i < activeTags.Count; i++ )
                activeTags[ i ].SetTargetScreenPosition( screenPositions[ i ], slideSpeed );
        }
    }
}