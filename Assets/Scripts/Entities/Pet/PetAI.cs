using UnityEngine;

namespace StackAndBreak.Entities.Pet
{
    public class PetAI : MonoBehaviour
    {
        [Header("AI Settings")]
        [SerializeField] private float followDistance = 5f;
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private float moveSpeed = 3f;

        private Transform target;
        private Transform owner;
        private PetController petController;

        private void Awake()
        {
            petController = GetComponent<PetController>();
        }

        private void Update()
        {
            if (target != null)
            {
                HandleCombat();
            }
            else if (owner != null)
            {
                HandleFollow();
            }
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void SetOwner(Transform ownerTransform)
        {
            owner = ownerTransform;
        }

        private void HandleCombat()
        {
            float distanceToTarget = Vector2.Distance(transform.position, target.position);

            if (distanceToTarget <= attackRange)
            {
                // 공격
                Attack();
            }
            else
            {
                // 이동
                MoveTowards(target.position);
            }
        }

        private void HandleFollow()
        {
            float distanceToOwner = Vector2.Distance(transform.position, owner.position);

            if (distanceToOwner > followDistance)
            {
                MoveTowards(owner.position);
            }
        }

        private void MoveTowards(Vector2 destination)
        {
            Vector2 direction = (destination - (Vector2)transform.position).normalized;
            transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
        }

        private void Attack()
        {
            // 공격 로직
            if (petController != null)
            {
                // 데미지 처리
            }
        }
    }
}

