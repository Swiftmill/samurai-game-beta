using UnityEngine;

namespace SamuraiDuel.Balance
{
    [CreateAssetMenu(menuName = "SamuraiDuel/Character Stats", fileName = "CharacterStats")]
    public class CharacterStats : ScriptableObject
    {
        [Header("Vitals")]
        public float MaxHealth = 150f;
        public float MaxStamina = 120f;
        public float MaxPoise = 80f;

        [Header("Movement")]
        public float WalkSpeed = 2f;
        public float RunSpeed = 4f;
        public float SprintSpeed = 6f;
        public float DodgeDistance = 4f;
        public float DodgeCooldown = 2f;

        [Header("Combat")]
        public float AttackStaminaThreshold = 30f;
        public float HeavyAttackProbability = 0.3f;
        public float PreferredAttackDistance = 2.5f;
        public float EngageDistance = 10f;
        public float DisengageDistance = 15f;
        public float RecoverDuration = 2.5f;
        public float DodgeChance = 0.25f;
        public float StaminaRegenRate = 25f;
        public float StaminaRegenDelay = 1f;
        public float BlockDamageReduction = 0.4f;
        public float BlockStaminaCost = 0.6f;
        public float StunDurationOnPoiseBreak = 2.5f;
        public float RollCost = 20f;
    }
}
