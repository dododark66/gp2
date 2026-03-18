#if UNITY_EDITOR
using UnityEngine;

namespace Tooling.SignalLogic
{
    public static class GizmoUtility
    {
        public static void DrawFlowIndicator( Vector3 from, Vector3 to )
        {
            var t = Mathf.Repeat( Time.realtimeSinceStartup * 0.5f, 1f );
            var dotPosition = Vector3.Lerp( from, to, t );
            Gizmos.DrawSphere( dotPosition, 0.05f );
        }
    }
}
#endif