using System;
using UnityEngine;

namespace SamuraiDuel.Combat
{
    [Serializable]
    public struct DamageInfo
    {
        public float Damage;
        public float PoiseDamage;
        public Vector3 Direction;

        public DamageInfo(float damage, float poiseDamage, Vector3 direction)
        {
            Damage = damage;
            PoiseDamage = poiseDamage;
            Direction = direction;
        }
    }

    /// <summary>
    /// Base component for objects that can receive melee damage and poise impact.
    /// </summary>
    public class Damageable : MonoBehaviour
    {
        public event Action<DamageInfo> OnDamaged;

        public virtual void ReceiveHit(DamageInfo info)
        {
            OnDamaged?.Invoke(info);
        }
    }
}
