using UnityEngine;
using Balance = SamuraiDuel.Balance;

namespace SamuraiDuel.Enemy
{
    /// <summary>
    /// Simple proxy to expose health values for UI without coupling to animation events.
    /// </summary>
    public class EnemyStatsProxy : MonoBehaviour
    {
        [SerializeField] private Balance.CharacterStats stats;
        [SerializeField] private float currentHealth;

        public float HealthNormalized => Mathf.Approximately(stats.MaxHealth, 0f) ? 0f : currentHealth / stats.MaxHealth;

        private void Awake()
        {
            currentHealth = stats.MaxHealth;
        }

        public void SetHealth(float value)
        {
            currentHealth = Mathf.Clamp(value, 0f, stats.MaxHealth);
        }
    }
}
