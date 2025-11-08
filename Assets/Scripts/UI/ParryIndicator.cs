using UnityEngine;
using UnityEngine.UI;

namespace SamuraiDuel.UI
{
    public class ParryIndicator : MonoBehaviour
    {
        [SerializeField] private Image indicatorImage;
        [SerializeField] private SamuraiDuel.Combat.ParryWindow parryWindow;
        [SerializeField] private Color idleColor = new Color(1f, 1f, 1f, 0.1f);
        [SerializeField] private Color activeColor = new Color(0.2f, 0.8f, 1f, 0.8f);

        private void Update()
        {
            if (indicatorImage == null || parryWindow == null) return;

            float t = parryWindow.IsActive ? parryWindow.WindowNormalized : 0f;
            indicatorImage.color = Color.Lerp(idleColor, activeColor, t);
            indicatorImage.enabled = parryWindow.IsActive || t > 0.01f;
        }
    }
}
