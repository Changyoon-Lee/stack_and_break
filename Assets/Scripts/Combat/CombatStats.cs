using UnityEngine;

namespace StackAndBreak.Combat
{
    public class CombatStats : MonoBehaviour
    {
        [Header("Base Stats")]
        [SerializeField] private float attackPower = 10f;
        [SerializeField] private float defense = 5f;
        [SerializeField] private float attackSpeed = 1f;
        [SerializeField] private float criticalChance = 0.1f;
        [SerializeField] private float criticalDamage = 1.5f;

        // 버프/디버프로 인한 임시 수치
        private float attackPowerModifier = 0f;
        private float defenseModifier = 0f;
        private float attackSpeedModifier = 0f;

        public float GetAttackPower()
        {
            return attackPower + attackPowerModifier;
        }

        public float GetDefense()
        {
            return defense + defenseModifier;
        }

        public float GetAttackSpeed()
        {
            return Mathf.Max(0.1f, attackSpeed + attackSpeedModifier);
        }

        public float GetCriticalChance()
        {
            return criticalChance;
        }

        public float GetCriticalDamage()
        {
            return criticalDamage;
        }

        public void AddModifier(float attackMod, float defenseMod, float speedMod)
        {
            attackPowerModifier += attackMod;
            defenseModifier += defenseMod;
            attackSpeedModifier += speedMod;
        }

        public void RemoveModifier(float attackMod, float defenseMod, float speedMod)
        {
            attackPowerModifier -= attackMod;
            defenseModifier -= defenseMod;
            attackSpeedModifier -= speedMod;
        }
    }
}

