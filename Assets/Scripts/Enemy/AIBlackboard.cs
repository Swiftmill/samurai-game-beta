using UnityEngine;

namespace SamuraiDuel.Enemy
{
    /// <summary>
    /// Lightweight data container shared by behaviour states.
    /// </summary>
    public class AIBlackboard : MonoBehaviour
    {
        public Transform Player;
        public Combat.Weapon Weapon;
        public SamuraiAI AI;
        public Balance.CharacterStats Stats;

        public float CurrentHealth;
        public float CurrentStamina;
        public float CurrentPoise;
        public bool IsStunned;
        public float StunTimer;

        private void Awake()
        {
            if (AI == null)
            {
                AI = GetComponent<SamuraiAI>();
            }
        }
    }
}
