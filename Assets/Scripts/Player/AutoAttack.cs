using UnityEngine;
using StackAndBreak.Combat;
using StackAndBreak.Player;
using StackAndBreak.Entities.Box;
using StackAndBreak.Entities.Boss;
using StackAndBreak.Weapons;
using StackAndBreak.Network;

namespace StackAndBreak.Player
{
    /// <summary>
    /// 자동 공격 시스템 - 새로운 데미지 시스템 사용
    /// </summary>
    public class AutoAttack : MonoBehaviour
    {
        [Header("Attack Settings")]
        [SerializeField] private float attackRange = 5f;
        [SerializeField] private LayerMask targetLayer;

        private PlayerStats playerStats;
        private PlayerController playerController;
        private WeaponController weaponController;
        private float attackTimer = 0f;
        private Transform currentTarget;
        private string playerId;
        private bool isLocalPlayer = false;

        private void Awake()
        {
            playerStats = GetComponent<PlayerStats>();
            playerController = GetComponent<PlayerController>();
            weaponController = GetComponent<WeaponController>();
            
            if (weaponController == null)
            {
                weaponController = GetComponentInParent<WeaponController>();
            }
        }

        private void Update()
        {
            if (!isLocalPlayer) return; // 로컬 플레이어만 자동 공격

            attackTimer += Time.deltaTime;

            if (attackTimer >= GetAttackInterval())
            {
                FindAndAttackTarget();
                attackTimer = 0f;
            }
        }

        public void SetPlayerId(string id, bool local)
        {
            playerId = id;
            isLocalPlayer = local;
        }

        private float GetAttackInterval()
        {
            if (weaponController != null && weaponController.AttackerStats != null)
            {
                // 무기 공격 속도 사용 (나중에 무기 시스템에서 가져오기)
                return 1f / (playerStats != null ? playerStats.GetAttackSpeed() : 1f);
            }
            
            if (playerStats != null)
            {
                return 1f / playerStats.GetAttackSpeed();
            }
            return 1f;
        }

        private void FindAndAttackTarget()
        {
            // 범위 내 모든 타겟 찾기
            Collider2D[] targets = Physics2D.OverlapCircleAll(transform.position, attackRange, targetLayer);

            if (targets.Length > 0)
            {
                // 가장 가까운 타겟 찾기
                Transform closestTarget = null;
                float closestDistance = float.MaxValue;

                foreach (var target in targets)
                {
                    // 상자 또는 보스인지 확인
                    BoxController box = target.GetComponent<BoxController>();
                    BossController boss = target.GetComponent<BossController>();

                    if (box == null && boss == null) continue;

                    float distance = Vector2.Distance(transform.position, target.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestTarget = target.transform;
                    }
                }

                if (closestTarget != null)
                {
                    AttackTarget(closestTarget);
                }
            }
        }

        private void AttackTarget(Transform target)
        {
            currentTarget = target;
            BoxController box = target.GetComponent<BoxController>();
            BossController boss = target.GetComponent<BossController>();

            if (weaponController == null || weaponController.AttackerStats == null)
            {
                Debug.LogWarning("WeaponController or AttackerStats not found");
                return;
            }

            AttackerStats attacker = weaponController.AttackerStats;
            Vector2 attackPosition = transform.position;
            Vector2 attackDirection = (target.position - transform.position).normalized;

            // 상자 공격
            if (box != null)
            {
                box.TakeBreakDamage(attacker, playerController);
                
                // 서버로 공격 메시지 전송
                if (NetworkManager.Instance != null && NetworkManager.Instance.IsConnected)
                {
                    float damage = attacker.attack * (1f + attacker.attackMultiplier);
                    NetworkManager.Instance.SendPlayerAttack(attackPosition, attackDirection, damage);
                }
            }
            // 보스 공격
            else if (boss != null)
            {
                // TODO: 보스 공격도 새로운 시스템으로 업데이트
                if (DamageSystem.Instance != null)
                {
                    DamageSystem.Instance.ApplyPhysicalHit(attacker, boss.GetTargetStats(), isBoss: true);
                }
                
                // 서버로 공격 메시지 전송
                if (NetworkManager.Instance != null && NetworkManager.Instance.IsConnected)
                {
                    float damage = attacker.attack * (1f + attacker.attackMultiplier);
                    NetworkManager.Instance.SendPlayerAttack(attackPosition, attackDirection, damage);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
