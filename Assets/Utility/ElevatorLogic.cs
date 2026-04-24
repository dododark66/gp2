using UnityEngine;

namespace Utility
{
    [RequireComponent(typeof(Animator))]
    public class ElevatorLogic : MonoBehaviour
    {
        public float openSpeed = 1f;
        public float closeSpeed = 1f;

        private static readonly int ElevOpenCloseHash = Animator.StringToHash("Elev_OpenClose");

        private Animator animator;
        private bool isOpen;
        private float currentValue;

        private void Start()
        {
            animator = GetComponent<Animator>();
        }

        public void ForceOpen()  => isOpen = true;
        public void ForceClose() => isOpen = false;

        private void Update()
        {
            var target = isOpen ? 1f : 0f;
            var speed  = isOpen ? openSpeed : closeSpeed;
            currentValue = Mathf.MoveTowards(currentValue, target, speed * Time.deltaTime);
            animator.SetFloat(ElevOpenCloseHash, currentValue);
        }
    }
}