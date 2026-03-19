using Sirenix.OdinInspector.Editor;
using Tooling.Conductors;
using UnityEditor;

namespace Tooling.Editor.Conductors
{
    [ CustomEditor( typeof(Conductor) ) ]
    public class ConductorEditor : OdinEditor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            var conductor = ( Conductor ) target;
            conductor.EnsureInfluenceColliderEditor();
        }
    }
}