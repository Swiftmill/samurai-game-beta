using UnityEngine;
using Balance = SamuraiDuel.Balance;

namespace SamuraiDuel.Combat
{
    /// <summary>
    /// Represents a melee weapon. Delegates hit detection to the Hitbox component
    /// and applies stamina/damage costs based on the configured stats.
    /// </summary>
    [RequireComponent(typeof(Hitbox))]
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private Balance.WeaponStats weaponStats;
        [SerializeField] private AudioSource swingAudio;
        [SerializeField] private AudioClip lightAttackClip;
        [SerializeField] private AudioClip heavyAttackClip;

        private Hitbox hitbox;

        public Balance.WeaponStats Stats => weaponStats;

        private void Awake()
        {
            hitbox = GetComponent<Hitbox>();
            hitbox.Configure(weaponStats);
        }

        public void PlayLightSwing()
        {
            if (swingAudio != null && lightAttackClip != null)
            {
                swingAudio.PlayOneShot(lightAttackClip);
            }
        }

        public void PlayHeavySwing()
        {
            if (swingAudio != null && heavyAttackClip != null)
            {
                swingAudio.PlayOneShot(heavyAttackClip);
            }
        }

        public void EnableHitbox() => hitbox.SetActive(true);

        public void DisableHitbox() => hitbox.SetActive(false);
    }
}
