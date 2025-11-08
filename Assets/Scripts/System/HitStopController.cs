using System.Collections;
using UnityEngine;

namespace SamuraiDuel.System
{
    /// <summary>
    /// Applies short hit stop effect to intensify combat feedback.
    /// </summary>
    public class HitStopController : MonoBehaviour
    {
        [SerializeField] private float globalTimeScale = 0.05f;

        private bool isHitStopActive;

        public void ApplyHitStop(float duration)
        {
            if (!gameObject.activeInHierarchy) return;
            StartCoroutine(HitStopRoutine(duration));
        }

        private IEnumerator HitStopRoutine(float duration)
        {
            if (isHitStopActive) yield break;
            isHitStopActive = true;
            float originalTimeScale = Time.timeScale;
            Time.timeScale = globalTimeScale;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = originalTimeScale;
            isHitStopActive = false;
        }
    }
}
