using System.Collections;
using UnityEngine;

namespace SamuraiDuel.Combat
{
    /// <summary>
    /// Controls the active parry window for blocking.
    /// </summary>
    public class ParryWindow : MonoBehaviour
    {
        [SerializeField] private float parryDuration = 0.2f;
        [SerializeField] private AnimationCurve stunDurationByAccuracy = AnimationCurve.Linear(0, 1.5f, 1, 3f);

        private bool isActive;
        private float windowStart;

        public bool IsActive => isActive;

        public float WindowNormalized
        {
            get
            {
                if (!isActive) return 0f;
                return Mathf.Clamp01((Time.time - windowStart) / parryDuration);
            }
        }

        public void BeginWindow()
        {
            isActive = true;
            windowStart = Time.time;
            StopAllCoroutines();
            StartCoroutine(EndWindowAfterDelay());
        }

        public bool TryParry()
        {
            if (!isActive) return false;
            float accuracy = 1f - WindowNormalized;
            float stunDuration = stunDurationByAccuracy.Evaluate(accuracy);
            SendMessageUpwards("OnSuccessfulParry", stunDuration, SendMessageOptions.DontRequireReceiver);
            isActive = false;
            return true;
        }

        private IEnumerator EndWindowAfterDelay()
        {
            yield return new WaitForSeconds(parryDuration);
            isActive = false;
        }
    }
}
