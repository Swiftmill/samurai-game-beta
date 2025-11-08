using UnityEngine;

namespace SamuraiDuel.UI
{
    public class TargetUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform reticle;
        [SerializeField] private Camera worldCamera;

        private Transform trackedTarget;

        private void Awake()
        {
            if (worldCamera == null)
            {
                worldCamera = Camera.main;
            }
        }

        private void LateUpdate()
        {
            if (trackedTarget == null)
            {
                Hide();
                return;
            }

            Vector3 screenPoint = worldCamera.WorldToScreenPoint(trackedTarget.position + Vector3.up * 1.8f);
            reticle.position = screenPoint;
            canvasGroup.alpha = 1f;
        }

        public void Show(Transform target)
        {
            trackedTarget = target;
        }

        public void Hide()
        {
            trackedTarget = null;
            canvasGroup.alpha = 0f;
        }
    }
}
