using UnityEngine;

namespace Tooling.DevConsole
{
    public class DevConsoleTarget : MonoBehaviour
    {
        [ SerializeField ]
        private Camera targetCamera;

        [ SerializeField ]
        private float maxDistance = 20f;

        public static string CurrentTargetName { get; private set; } = string.Empty;
        public static GameObject CurrentTarget { get; private set; }

        private void Update()
        {
            if( targetCamera == null ) return;

            var ray = new Ray( targetCamera.transform.position, targetCamera.transform.forward );
            if( Physics.Raycast( ray, out RaycastHit hit, maxDistance ) )
            {
                CurrentTarget = hit.collider.gameObject;
                CurrentTargetName = hit.collider.gameObject.name;
            }
            else
            {
                CurrentTarget = null;
                CurrentTargetName = string.Empty;
            }
        }
    }
}