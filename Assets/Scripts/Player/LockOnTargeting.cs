using UnityEngine;

namespace SamuraiDuel.Player
{
    public class LockOnTargeting : MonoBehaviour
    {
        [SerializeField] private float maxLockDistance = 20f;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private LayerMask targetLayer = ~0;
        [SerializeField] private UI.TargetUI targetUI;

        private Transform currentTarget;
        private readonly Collider[] overlapResults = new Collider[16];

        public Transform CurrentTarget => currentTarget;

        private void Update()
        {
            if (currentTarget != null)
            {
                cameraPivot.LookAt(currentTarget);
                targetUI.Show(currentTarget);
            }
            else
            {
                targetUI.Hide();
            }
        }

        public void ToggleLockOn()
        {
            if (currentTarget != null)
            {
                currentTarget = null;
                return;
            }

            currentTarget = FindBestTarget();
        }

        private Transform FindBestTarget()
        {
            int hits = Physics.OverlapSphereNonAlloc(transform.position, maxLockDistance, overlapResults, targetLayer);
            Transform best = null;
            float bestScore = Mathf.Infinity;
            Vector3 forward = transform.forward;

            for (int i = 0; i < hits; i++)
            {
                Transform candidate = overlapResults[i].transform;
                if (candidate == transform) continue;

                Vector3 toTarget = candidate.position - transform.position;
                float angle = Vector3.Angle(forward, toTarget);
                float distance = toTarget.magnitude;
                float score = angle + distance * 0.5f;

                if (score < bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }

            return best;
        }

        public void NotifyParry(float stunDuration)
        {
            if (currentTarget == null) return;
            if (currentTarget.TryGetComponent(out Enemy.SamuraiAI ai))
            {
                ai.ApplyStun(stunDuration);
            }
        }

        public void TryExecuteFinisher()
        {
            if (currentTarget == null) return;
            if (currentTarget.TryGetComponent(out Enemy.SamuraiAI ai))
            {
                ai.TryExecuteFinisher();
            }
        }
    }
}
