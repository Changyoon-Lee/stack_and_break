using UnityEngine;

namespace StackAndBreak.Combat
{
    public class CombatEntity : MonoBehaviour
    {
        [Header("Combat Stats")]
        [SerializeField] protected float maxHP = 100f;
        [SerializeField] protected float currentHP;
        [SerializeField] protected float maxShield = 0f;
        [SerializeField] protected float currentShield;
        [SerializeField] protected float baseDamage = 10f;

        protected CombatStats combatStats;

        public float CurrentHP => currentHP;
        public float MaxHP => maxHP;
        public float CurrentShield => currentShield;
        public float MaxShield => maxShield;

        protected virtual void Awake()
        {
            combatStats = GetComponent<CombatStats>();
            currentHP = maxHP;
            currentShield = maxShield;
        }

        public virtual void TakeDamage(float damage)
        {
            float remainingDamage = damage;

            // Shield 먼저 감소
            if (currentShield > 0)
            {
                float shieldDamage = Mathf.Min(currentShield, remainingDamage);
                currentShield -= shieldDamage;
                remainingDamage -= shieldDamage;
            }

            // 남은 데미지를 HP에 적용
            if (remainingDamage > 0)
            {
                currentHP = Mathf.Max(0, currentHP - remainingDamage);
                
                if (currentHP <= 0)
                {
                    OnDeath();
                }
            }
        }

        public virtual void Heal(float amount)
        {
            currentHP = Mathf.Min(maxHP, currentHP + amount);
        }

        public virtual void AddShield(float amount)
        {
            currentShield = Mathf.Min(maxShield, currentShield + amount);
        }

        protected virtual void OnDeath()
        {
            // 사망 처리
            Debug.Log($"{gameObject.name} has died");
        }
    }
}

