using UnityEngine;

namespace SamuraiDuel.Combat
{
    /// <summary>
    /// Spawns simple VFX and handles screen flash upon successful hits.
    /// </summary>
    public class ImpactFeedback : MonoBehaviour
    {
        [SerializeField] private ParticleSystem impactParticles;
        [SerializeField] private Animator impactAnimator;

        public void PlayImpact(Vector3 position)
        {
            if (impactParticles != null)
            {
                impactParticles.transform.position = position;
                impactParticles.Play();
            }

            if (impactAnimator != null)
            {
                impactAnimator.SetTrigger("Flash");
            }
        }
    }
}
