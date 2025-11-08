using UnityEngine;
using UnityEngine.UI;

namespace SamuraiDuel.UI
{
    public class HealthBar : MonoBehaviour
    {
        [SerializeField] private Image fillImage;

        public void SetValue(float normalized)
        {
            if (fillImage != null)
            {
                fillImage.fillAmount = Mathf.Clamp01(normalized);
            }
        }
    }
}
