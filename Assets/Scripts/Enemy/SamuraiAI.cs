using SamuraiDuel.Combat;
using SamuraiDuel.System;
using UnityEngine;
using Balance = SamuraiDuel.Balance;

namespace SamuraiDuel.Enemy
{
    [RequireComponent(typeof(CharacterController))]
    public class SamuraiAI : Damageable
    {
        [SerializeField] private Balance.CharacterStats stats;
        [SerializeField] private Balance.WeaponStats weaponStats;
        [SerializeField] private Animator animator;
        [SerializeField] private HitStopController hitStop;
        [SerializeField] private Transform patrolPointA;
        [SerializeField] private Transform patrolPointB;
        [SerializeField] private EnemyStatsProxy statsProxy;

        private CharacterController controller;
        private Transform player;
        private Vector3 currentDestination;
        private float currentHealth;
        private float currentStamina;
        private float currentPoise;
        private float attackCooldown;
        private float dodgeCooldown;
        private float stateTimer;
        private AIState currentState;
        private bool isStunned;
        private float stunTimer;

        private static readonly int AnimMoveSpeed = Animator.StringToHash("MoveSpeed");
        private static readonly int AnimLightAttackTrigger = Animator.StringToHash("LightAttack");
        private static readonly int AnimHeavyAttackTrigger = Animator.StringToHash("HeavyAttack");
        private static readonly int AnimDodgeTrigger = Animator.StringToHash("Dodge");
        private static readonly int AnimHitTrigger = Animator.StringToHash("Hit");
        private static readonly int AnimFinisherTrigger = Animator.StringToHash("Finisher");

        private enum AIState
        {
            Patrol,
            Engage,
            Recover
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            currentHealth = stats.MaxHealth;
            currentStamina = stats.MaxStamina;
            currentPoise = stats.MaxPoise;
            currentDestination = patrolPointA != null ? patrolPointA.position : transform.position;
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            UpdateProxy();
        }

        private void Update()
        {
            if (SystemMenu.IsPaused) return;

            attackCooldown -= Time.deltaTime;
            dodgeCooldown -= Time.deltaTime;
            stateTimer -= Time.deltaTime;

            if (isStunned)
            {
                stunTimer -= Time.deltaTime;
                if (stunTimer <= 0f)
                {
                    isStunned = false;
                }
                else
                {
                    return;
                }
            }

            switch (currentState)
            {
                case AIState.Patrol:
                    UpdatePatrol();
                    break;
                case AIState.Engage:
                    UpdateEngage();
                    break;
                case AIState.Recover:
                    UpdateRecover();
                    break;
            }

            RegenerateStamina();
        }

        private void UpdatePatrol()
        {
            if (player == null)
            {
                player = GameObject.FindGameObjectWithTag("Player")?.transform;
                return;
            }

            float distance = Vector3.Distance(transform.position, player.position);
            if (distance < stats.EngageDistance)
            {
                currentState = AIState.Engage;
                return;
            }

            MoveTowards(currentDestination, stats.WalkSpeed);

            if (Vector3.Distance(transform.position, currentDestination) < 1f)
            {
                currentDestination = currentDestination == patrolPointA.position ? patrolPointB.position : patrolPointA.position;
            }
        }

        private void UpdateEngage()
        {
            if (player == null) return;

            float distance = Vector3.Distance(transform.position, player.position);
            Vector3 direction = (player.position - transform.position).normalized;
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

            if (distance > stats.DisengageDistance)
            {
                currentState = AIState.Patrol;
                return;
            }

            if (currentStamina < stats.AttackStaminaThreshold)
            {
                currentState = AIState.Recover;
                stateTimer = stats.RecoverDuration;
                return;
            }

            if (distance > stats.PreferredAttackDistance)
            {
                MoveTowards(player.position, stats.RunSpeed);
            }
            else
            {
                controller.Move(Vector3.zero);

                if (dodgeCooldown <= 0f && Random.value < stats.DodgeChance)
                {
                    Dodge(direction);
                    return;
                }

                if (attackCooldown <= 0f)
                {
                    ExecuteAttack();
                }
            }
        }

        private void UpdateRecover()
        {
            if (stateTimer <= 0f)
            {
                currentState = AIState.Engage;
                return;
            }
        }

        private void MoveTowards(Vector3 destination, float speed)
        {
            Vector3 toDestination = destination - transform.position;
            Vector3 move = toDestination.normalized * speed;
            controller.Move(move * Time.deltaTime);
            animator.SetFloat(AnimMoveSpeed, move.magnitude);
        }

        private void RegenerateStamina()
        {
            if (currentStamina < stats.MaxStamina)
            {
                currentStamina = Mathf.Min(stats.MaxStamina, currentStamina + stats.StaminaRegenRate * Time.deltaTime);
            }
        }

        private void ExecuteAttack()
        {
            if (weaponStats == null) return;

            bool performHeavy = Random.value < stats.HeavyAttackProbability;
            if (performHeavy && currentStamina >= weaponStats.HeavyStaminaCost)
            {
                currentStamina -= weaponStats.HeavyStaminaCost;
                attackCooldown = weaponStats.HeavyCooldown;
                animator.SetTrigger(AnimHeavyAttackTrigger);
            }
            else if (currentStamina >= weaponStats.LightStaminaCost)
            {
                currentStamina -= weaponStats.LightStaminaCost;
                attackCooldown = weaponStats.LightCooldown;
                animator.SetTrigger(AnimLightAttackTrigger);
            }
        }

        private void Dodge(Vector3 direction)
        {
            Vector3 dodgeDir = Quaternion.Euler(0f, Random.Range(-90f, 90f), 0f) * -direction;
            controller.Move(dodgeDir.normalized * stats.DodgeDistance);
            animator.SetTrigger(AnimDodgeTrigger);
            dodgeCooldown = stats.DodgeCooldown;
        }

        public override void ReceiveHit(DamageInfo info)
        {
            base.ReceiveHit(info);
            if (isStunned) return;

            currentHealth = Mathf.Max(0f, currentHealth - info.Damage);
            currentPoise = Mathf.Max(0f, currentPoise - info.PoiseDamage);
            attackCooldown = weaponStats.PostHitCooldown;
            animator.SetTrigger(AnimHitTrigger);
            if (weaponStats != null)
            {
                hitStop.ApplyHitStop(weaponStats.HitStopDuration);
            }
            UpdateProxy();

            if (currentPoise <= 0f)
            {
                ApplyStun(stats.StunDurationOnPoiseBreak);
            }

            if (currentHealth <= 0f)
            {
                Die();
            }
        }

        public void ApplyStun(float duration)
        {
            isStunned = true;
            stunTimer = duration;
            animator.SetTrigger(AnimHitTrigger);
        }

        public void TryExecuteFinisher()
        {
            if (currentHealth / stats.MaxHealth > 0.2f && !isStunned)
            {
                return;
            }

            animator.SetTrigger(AnimFinisherTrigger);
            currentHealth = 0f;
            UpdateProxy();
            Die();
        }

        private void UpdateProxy()
        {
            if (statsProxy != null)
            {
                statsProxy.SetHealth(currentHealth);
            }
        }

        private void Die()
        {
            SystemMenu.ShowVictory();
            enabled = false;
        }
    }
}
