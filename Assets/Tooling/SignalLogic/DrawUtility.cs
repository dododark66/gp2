#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace Tooling.SignalLogic
{
    public static class DrawUtility
    {
        public static void DrawFlowIndicator( Vector3 from, Vector3 to, Color color )
        {
            var t = Mathf.Repeat( Time.realtimeSinceStartup * 0.5f, 1f );
            var dotPosition = Vector3.Lerp( from, to, t );

            var prevZTest = Handles.zTest;
            Handles.zTest = UnityEngine.Rendering.CompareFunction.Always;
            Handles.color = color;
            Handles.DrawWireDisc( dotPosition, Vector3.up, 0.05f );
            Handles.DrawWireDisc( dotPosition, Vector3.right, 0.05f );
            Handles.DrawWireDisc( dotPosition, Vector3.forward, 0.05f );
            Handles.zTest = prevZTest;
        }

        public static void DrawLine( Vector3 from, Vector3 to, Color color )
        {
            var prevZTest = Handles.zTest;
            Handles.zTest = UnityEngine.Rendering.CompareFunction.Always;
            Handles.color = color;
            Handles.DrawDottedLine( from, to, 4f );
            Handles.zTest = prevZTest;
        }

        public static void DrawSphere( Vector3 center, float radius, Color color )
        {
            var prevZTest = Handles.zTest;
            Handles.zTest = UnityEngine.Rendering.CompareFunction.Always;
            Handles.color = color;
            Handles.DrawWireDisc( center, Vector3.up, radius );
            Handles.DrawWireDisc( center, Vector3.right, radius );
            Handles.DrawWireDisc( center, Vector3.forward, radius );
            Handles.zTest = prevZTest;
        }

        public static void DrawCube( Vector3 center, Vector3 size, Color color )
        {
            var prevZTest = Handles.zTest;
            Handles.zTest = UnityEngine.Rendering.CompareFunction.Always;
            Handles.color = color;
            Handles.DrawWireCube( center, size );
            Handles.zTest = prevZTest;
        }
    }
}
#endif