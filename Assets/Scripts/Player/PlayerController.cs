using SamuraiDuel.Combat;
using SamuraiDuel.System;
using UnityEngine;
using Balance = SamuraiDuel.Balance;

namespace SamuraiDuel.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(StaminaSystem))]
    public class PlayerController : Damageable
    {
        [Header("References")]
        [SerializeField] private Balance.CharacterStats playerStats;
        [SerializeField] private Weapon weapon;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform cameraRoot;
        [SerializeField] private LockOnTargeting lockOnTargeting;
        [SerializeField] private Combat.ParryWindow parryWindow;
        [SerializeField] private HitStopController hitStop;

        [Header("Movement")]
        [SerializeField] private float walkSpeed = 2f;
        [SerializeField] private float runSpeed = 5f;
        [SerializeField] private float sprintSpeed = 7f;
        [SerializeField] private float rollDistance = 5f;
        [SerializeField] private float gravity = -30f;

        [Header("Audio")]
        [SerializeField] private AudioSource footstepAudio;

        private CharacterController characterController;
        private StaminaSystem staminaSystem;
        private Vector3 velocity;
        private bool isSprinting;
        private bool isRolling;
        private float rollTimer;
        private float comboTimer;
        private int comboStep;
        private bool isBlocking;
        private bool isStunned;
        private float stunTimer;
        private float currentHealth;
        private float currentPoise;

        public float HealthNormalized => Mathf.Clamp01(currentHealth / playerStats.MaxHealth);
        public float StaminaNormalized => staminaSystem.Normalized;

        private static readonly int AnimSpeed = Animator.StringToHash("Speed");
        private static readonly int AnimAttackIndex = Animator.StringToHash("AttackIndex");
        private static readonly int AnimLightAttackTrigger = Animator.StringToHash("LightAttack");
        private static readonly int AnimHeavyAttackTrigger = Animator.StringToHash("HeavyAttack");
        private static readonly int AnimRollTrigger = Animator.StringToHash("Roll");
        private static readonly int AnimBlock = Animator.StringToHash("IsBlocking");
        private static readonly int AnimHit = Animator.StringToHash("Hit");
        private static readonly int AnimStun = Animator.StringToHash("Stunned");

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            staminaSystem = GetComponent<StaminaSystem>();
            currentHealth = playerStats != null ? playerStats.MaxHealth : 100f;
            currentPoise = playerStats != null ? playerStats.MaxPoise : 50f;
        }

        private void Update()
        {
            if (SystemMenu.IsPaused) return;
            HandleStun();
            if (isStunned) return;

            HandleMovement();
            HandleCombat();
        }

        private void HandleMovement()
        {
            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            input = Vector3.ClampMagnitude(input, 1f);

            bool wantsLockOn = Input.GetKeyDown(KeyCode.LeftControl) || Input.GetMouseButtonDown(2);
            if (wantsLockOn)
            {
                lockOnTargeting.ToggleLockOn();
            }

            Transform cam = Camera.main.transform;
            Vector3 camForward = Vector3.Scale(cam.forward, new Vector3(1, 0, 1)).normalized;
            Vector3 camRight = cam.right;
            Vector3 moveDir = camForward * input.z + camRight * input.x;

            isSprinting = Input.GetKey(KeyCode.LeftShift) && staminaSystem.Current > 0.1f && input.magnitude > 0.1f;
            bool walkModifier = Input.GetKey(KeyCode.LeftAlt);
            float speed = walkModifier ? walkSpeed : (isSprinting ? sprintSpeed : runSpeed);

            if (isRolling)
            {
                rollTimer -= Time.deltaTime;
                if (rollTimer <= 0f)
                {
                    isRolling = false;
                }
            }
            else
            {
                Vector3 displacement = moveDir * speed;
                if (displacement.magnitude > 0.1f && footstepAudio != null && !footstepAudio.isPlaying)
                {
                    footstepAudio.Play();
                }
                characterController.Move(displacement * Time.deltaTime);
            }

            if (characterController.isGrounded && velocity.y < 0f)
            {
                velocity.y = -2f;
            }

            velocity.y += gravity * Time.deltaTime;
            characterController.Move(velocity * Time.deltaTime);

            animator.SetFloat(AnimSpeed, moveDir.magnitude * (isSprinting ? 1.5f : 1f));

            if (Input.GetKeyDown(KeyCode.Space) && characterController.isGrounded && !isRolling)
            {
                TryRoll(moveDir);
            }
        }

        private void HandleCombat()
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f)
            {
                comboStep = 0;
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                TryExecuteFinisher();
            }

            if (Input.GetMouseButtonDown(0))
            {
                TryLightAttack();
            }

            if (Input.GetMouseButtonDown(1))
            {
                TryHeavyAttack();
            }

            isBlocking = Input.GetKey(KeyCode.F) || Input.GetMouseButton(1);
            animator.SetBool(AnimBlock, isBlocking);

            if (isBlocking)
            {
                if (!parryWindow.IsActive && Input.GetMouseButtonDown(1))
                {
                    parryWindow.BeginWindow();
                }
            }
        }

        private void TryLightAttack()
        {
            if (!CanAct()) return;
            if (weapon == null || weapon.Stats == null) return;
            if (!staminaSystem.TryConsume(weapon.Stats.LightStaminaCost)) return;

            comboStep = Mathf.Clamp(comboStep + 1, 1, 3);
            comboTimer = weapon.Stats.ComboResetTime;
            animator.SetInteger(AnimAttackIndex, comboStep);
            animator.SetTrigger(AnimLightAttackTrigger);
            weapon.PlayLightSwing();
        }

        private void TryHeavyAttack()
        {
            if (!CanAct()) return;
            if (weapon == null || weapon.Stats == null) return;
            if (!staminaSystem.TryConsume(weapon.Stats.HeavyStaminaCost)) return;

            animator.SetTrigger(AnimHeavyAttackTrigger);
            weapon.PlayHeavySwing();
        }

        private void TryRoll(Vector3 direction)
        {
            if (!staminaSystem.TryConsume(playerStats.RollCost)) return;

            Vector3 rollDir = direction.sqrMagnitude > 0.01f ? direction.normalized : transform.forward;
            characterController.Move(rollDir * rollDistance);
            animator.SetTrigger(AnimRollTrigger);
            rollTimer = 0.5f;
            isRolling = true;
        }

        private void TryExecuteFinisher()
        {
            if (!CanAct()) return;
            lockOnTargeting?.TryExecuteFinisher();
        }

        private bool CanAct()
        {
            return !isRolling && !animator.IsInTransition(0);
        }

        public override void ReceiveHit(DamageInfo info)
        {
            base.ReceiveHit(info);
            if (isBlocking)
            {
                bool parried = parryWindow.TryParry();
                if (parried)
                {
                    hitStop.ApplyHitStop(weapon.Stats.ParryHitStop);
                    return;
                }

                staminaSystem.ForceConsume(info.Damage * playerStats.BlockStaminaCost);
                info.Damage *= playerStats.BlockDamageReduction;
            }

            currentHealth = Mathf.Max(0f, currentHealth - info.Damage);
            currentPoise = Mathf.Max(0f, currentPoise - info.PoiseDamage);
            animator.SetTrigger(AnimHit);
            if (weapon?.Stats != null)
            {
                hitStop.ApplyHitStop(weapon.Stats.HitStopDuration);
            }

            if (currentPoise <= 0f)
            {
                OnSuccessfulParry(playerStats.StunDurationOnPoiseBreak);
            }

            if (currentHealth <= 0f)
            {
                Die();
            }
        }

        private void OnSuccessfulParry(float stunDuration)
        {
            lockOnTargeting.NotifyParry(stunDuration);
            animator.SetTrigger(AnimStun);
        }

        private void HandleStun()
        {
            if (!isStunned) return;
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0f)
            {
                isStunned = false;
            }
        }

        public void ApplyStun(float duration)
        {
            isStunned = true;
            stunTimer = duration;
            animator.SetTrigger(AnimStun);
        }

        public void RestorePoise()
        {
            currentPoise = playerStats.MaxPoise;
        }

        private void Die()
        {
            SystemMenu.ShowGameOver();
        }
    }
}
