using UnityEngine;
using Balance = SamuraiDuel.Balance;

namespace SamuraiDuel.Player
{
    /// <summary>
    /// Shared stamina system supporting spend, regen and events for UI.
    /// </summary>
    public class StaminaSystem : MonoBehaviour
    {
        [SerializeField] private Balance.CharacterStats stats;

        private float currentStamina;
        private float lastConsumeTime;

        public float Current => currentStamina;
        public float Max => stats != null ? stats.MaxStamina : 100f;
        public float Normalized => Mathf.Approximately(Max, 0f) ? 0f : currentStamina / Max;

        public System.Action<float> OnStaminaChanged;

        private void Awake()
        {
            currentStamina = Max;
        }

        private void Update()
        {
            Regenerate();
        }

        public bool TryConsume(float amount)
        {
            if (currentStamina < amount)
            {
                return false;
            }

            currentStamina = Mathf.Max(0f, currentStamina - amount);
            lastConsumeTime = Time.time;
            OnStaminaChanged?.Invoke(Normalized);
            return true;
        }

        public void ForceConsume(float amount)
        {
            currentStamina = Mathf.Max(0f, currentStamina - amount);
            lastConsumeTime = Time.time;
            OnStaminaChanged?.Invoke(Normalized);
        }

        private void Regenerate()
        {
            if (stats == null) return;
            if (Time.time - lastConsumeTime < stats.StaminaRegenDelay)
            {
                return;
            }

            if (currentStamina < Max)
            {
                currentStamina = Mathf.Min(Max, currentStamina + stats.StaminaRegenRate * Time.deltaTime);
                OnStaminaChanged?.Invoke(Normalized);
            }
        }
    }
}
