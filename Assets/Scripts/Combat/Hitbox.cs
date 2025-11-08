using System.Collections.Generic;
using UnityEngine;
using Balance = SamuraiDuel.Balance;

namespace SamuraiDuel.Combat
{
    /// <summary>
    /// Handles collision detection for melee weapons and applies damage to damageable targets.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Hitbox : MonoBehaviour
    {
        private readonly HashSet<Damageable> damagedTargets = new();
        private Collider cachedCollider;
        private Balance.WeaponStats weaponStats;
        [SerializeField] private ImpactFeedback impactFeedback;

        public bool IsActive => cachedCollider.enabled;

        private void Awake()
        {
            cachedCollider = GetComponent<Collider>();
            cachedCollider.isTrigger = true;
            cachedCollider.enabled = false;
        }

        public void Configure(Balance.WeaponStats stats)
        {
            weaponStats = stats;
        }

        public void SetActive(bool enabled)
        {
            cachedCollider.enabled = enabled;
            if (!enabled)
            {
                damagedTargets.Clear();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!cachedCollider.enabled) return;

            if (other.TryGetComponent(out Damageable damageable) && !damagedTargets.Contains(damageable))
            {
                damagedTargets.Add(damageable);
                float damage = weaponStats != null ? weaponStats.LightDamage : 10f;
                float poise = weaponStats != null ? weaponStats.LightPoiseDamage : 10f;
                damageable.ReceiveHit(new DamageInfo(damage, poise, transform.forward));
                impactFeedback?.PlayImpact(other.ClosestPoint(transform.position));
            }
        }
    }
}
