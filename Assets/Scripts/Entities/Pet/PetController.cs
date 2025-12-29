using UnityEngine;
using StackAndBreak.Combat;
using StackAndBreak.ScriptableObjects;

namespace StackAndBreak.Entities.Pet
{
    public class PetController : CombatEntity
    {
        [Header("Pet Settings")]
        [SerializeField] private PetData petData;
        [SerializeField] private PetAI petAI;

        private Transform target;

        protected override void Awake()
        {
            base.Awake();
            if (petAI == null)
            {
                petAI = GetComponent<PetAI>();
            }
        }

        private void Start()
        {
            InitializePet();
        }

        private void InitializePet()
        {
            if (petData != null)
            {
                maxHP = petData.maxHP;
                currentHP = maxHP;
                baseDamage = petData.baseDamage;
            }
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (petAI != null)
            {
                petAI.SetTarget(newTarget);
            }
        }

        public void UseAbility(int abilityIndex)
        {
            if (petData != null && abilityIndex < petData.abilities.Length)
            {
                // 펫 능력 사용
            }
        }
    }
}

