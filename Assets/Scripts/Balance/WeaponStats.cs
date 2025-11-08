using UnityEngine;

namespace SamuraiDuel.Balance
{
    [CreateAssetMenu(menuName = "SamuraiDuel/Weapon Stats", fileName = "WeaponStats")]
    public class WeaponStats : ScriptableObject
    {
        [Header("Damage")]
        public float LightDamage = 25f;
        public float HeavyDamage = 45f;
        public float LightPoiseDamage = 20f;
        public float HeavyPoiseDamage = 40f;

        [Header("Stamina Cost")]
        public float LightStaminaCost = 15f;
        public float HeavyStaminaCost = 30f;

        [Header("Timing")]
        public float LightCooldown = 1f;
        public float HeavyCooldown = 1.8f;
        public float ComboResetTime = 1.5f;
        public float HitStopDuration = 0.1f;
        public float ParryHitStop = 0.2f;
        public float PostHitCooldown = 1.2f;
    }
}
