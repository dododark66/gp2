using Sirenix.OdinInspector.Editor;
using Tooling.Conductors;
using UnityEditor;
using UnityEngine;

namespace Tooling.Editor.Conductors
{
    [ CustomEditor( typeof(Conductor) ) ]
    public class ConductorEditor : OdinEditor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            if( Application.isPlaying ) return;
            var conductor = ( Conductor ) target;
            conductor.EnsureInfluenceCollider();
        }
    }
}