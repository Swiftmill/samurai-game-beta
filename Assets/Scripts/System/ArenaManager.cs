using SamuraiDuel.Player;
using SamuraiDuel.UI;
using UnityEngine;
using SamuraiDuel.Enemy;

namespace SamuraiDuel.System
{
    public class ArenaManager : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private Enemy.SamuraiAI enemy;
        [SerializeField] private HealthBar playerHealthBar;
        [SerializeField] private StaminaBar playerStaminaBar;
        [SerializeField] private HealthBar enemyHealthBar;

        private void Start()
        {
            if (player != null)
            {
                player.OnDamaged += _ => UpdatePlayerBars();
            }

            UpdatePlayerBars();
            UpdateEnemyBar();
        }

        private void Update()
        {
            UpdateEnemyBar();
            if (playerStaminaBar != null)
            {
                playerStaminaBar.SetValue(player.StaminaNormalized);
            }
        }

        private void UpdatePlayerBars()
        {
            if (playerHealthBar != null)
            {
                playerHealthBar.SetValue(player.HealthNormalized);
            }
        }

        private void UpdateEnemyBar()
        {
            if (enemyHealthBar != null && enemy != null)
            {
                EnemyStatsProxy proxy = enemy.GetComponent<EnemyStatsProxy>();
                if (proxy != null)
                {
                    float normalized = Mathf.Clamp01(proxy.HealthNormalized);
                    enemyHealthBar.SetValue(normalized);
                }
            }
        }
    }
}
