using UnityEngine;
using StackAndBreak.Player;
using StackAndBreak.Data;
using StackAndBreak.Entities.Box;
using StackAndBreak.Combat;

namespace StackAndBreak.Pets
{
    /// <summary>
    /// 펫 컨트롤러 - 플레이어 따라다니기, 상자 자동 공격
    /// </summary>
    public class PetController : MonoBehaviour
    {
        [Header("Pet Settings")]
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float attackCooldown = 1f;

        private PetData petData;
        private PlayerController owner;
        private float followDistance;
        private float attackRange;
        private float attackTimer = 0f;
        private BoxController currentTarget;

        public PetData PetData => petData;

        /// <summary>
        /// 펫 초기화
        /// </summary>
        public void Initialize(PetData data, PlayerController ownerPlayer, float followDist = -1f, float attackRng = -1f)
        {
            petData = data;
            owner = ownerPlayer;

            // 펫 스탯 설정
            if (petData != null)
            {
                followDistance = followDist > 0 ? followDist : 2f;
                attackRange = attackRng > 0 ? attackRng : petData.attack_range;
                moveSpeed = petData.attack_speed * 2f; // 이동 속도는 공격 속도 기반
                attackCooldown = 1f / petData.attack_speed;
            }
            else
            {
                followDistance = followDist > 0 ? followDist : 2f;
                attackRange = attackRng > 0 ? attackRng : 3f;
            }
        }

        private void Update()
        {
            if (owner == null) return;

            // 플레이어 따라다니기
            FollowOwner();

            // 상자 자동 공격
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackCooldown)
            {
                FindAndAttackBox();
                attackTimer = 0f;
            }
        }

        /// <summary>
        /// 플레이어 따라다니기
        /// </summary>
        private void FollowOwner()
        {
            float distanceToOwner = Vector2.Distance(transform.position, owner.transform.position);

            if (distanceToOwner > followDistance)
            {
                Vector2 direction = ((Vector2)owner.transform.position - (Vector2)transform.position).normalized;
                transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
            }
        }

        /// <summary>
        /// 상자 찾아서 공격
        /// </summary>
        private void FindAndAttackBox()
        {
            // 범위 내 상자 찾기
            Collider2D[] boxes = Physics2D.OverlapCircleAll(transform.position, attackRange);

            BoxController closestBox = null;
            float closestDistance = float.MaxValue;

            foreach (var box in boxes)
            {
                BoxController boxController = box.GetComponent<BoxController>();
                if (boxController != null && !boxController.IsBroken)
                {
                    float distance = Vector2.Distance(transform.position, box.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestBox = boxController;
                    }
                }
            }

            if (closestBox != null)
            {
                AttackBox(closestBox);
            }
        }

        /// <summary>
        /// 상자 공격
        /// </summary>
        private void AttackBox(BoxController box)
        {
            if (box == null || petData == null || owner == null) return;

            // 펫의 AttackerStats 생성
            AttackerStats petAttacker = new AttackerStats
            {
                attack = petData.base_attack,
                attackSpeed = petData.attack_speed
            };

            // 상자에 데미지 적용
            box.TakeBreakDamage(petAttacker, owner);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}

