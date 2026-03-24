using UnityEngine;

namespace IK
{
    public class IK : MonoBehaviour
    {
        private Animator animator;

        [Header("IK Settings")]
        [Range(0, 1)] public float ikWeight = 1f;
        public LayerMask groundLayer;
        public float raycastDistance = 1.2f; // how far down to check for ground
        public float footOffset = 0.1f; // lift foot a little to avoid clipping

        private void Start()
        {
            animator = GetComponent<Animator>();
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (animator == null) return;

            // Process left and right foot
            HandleFootPlacement(AvatarIKGoal.LeftFoot);
            HandleFootPlacement(AvatarIKGoal.RightFoot);
        }

        private void HandleFootPlacement(AvatarIKGoal foot)
        {
            // Get the current foot position from animation
            Vector3 footPos = animator.GetIKPosition(foot);

            // Cast a ray downwards from slightly above the foot
            Ray ray = new Ray(footPos + Vector3.up, Vector3.down);

            if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance, groundLayer))
            {
                Vector3 targetPosition = hit.point + Vector3.up * footOffset;

                // Apply IK position
                animator.SetIKPositionWeight(foot, ikWeight);
                animator.SetIKRotationWeight(foot, ikWeight);
                animator.SetIKPosition(foot, targetPosition);

                // Rotate foot to align with ground normal
                Quaternion targetRotation = Quaternion.LookRotation(
                    Vector3.ProjectOnPlane(transform.forward, hit.normal),
                    hit.normal
                );
                animator.SetIKRotation(foot, targetRotation);
            }
            else
            {
                // If no ground detected, fade out IK
                animator.SetIKPositionWeight(foot, 0);
                animator.SetIKRotationWeight(foot, 0);
            }
        }
    }

}
