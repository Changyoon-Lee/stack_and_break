using System.Collections.Generic;
using UnityEngine;

namespace StackAndBreak.Combat
{
    /// <summary>
    /// 공격자 스탯 (무기 + 카드 효과 통합)
    /// </summary>
    [System.Serializable]
    public class AttackerStats
    {
        // 기본 공격력
        public float attack = 100f;

        // 공격력 배수
        public float attackMultiplier = 0f;

        // 최종 데미지 배수
        public float finalDamageMultiplier = 0f;

        // 보스 데미지 배수
        public float bossDamageMultiplier = 0f;

        // 치명타
        public float critChance = 0f; // 0-100
        public float critDamageMultiplier = 0.5f; // 기본 50%

        // Fire
        public float fireBase = 0f; // 기본 화염 데미지
        public float fireDamageMultiplier = 0f;
        public float fireApply = 0f; // 공격 시 적용할 화염 스택

        // Poison
        public float poisonBase = 0f; // 기본 독 데미지
        public float poisonDamageMultiplier = 0f;
        public float poisonApply = 0f; // 공격 시 적용할 독 스택

        // 공격 속도
        public float attackSpeed = 1f; // 초당 공격 횟수

        /// <summary>
        /// 무기 데이터로부터 스탯 초기화
        /// </summary>
        public void InitializeFromWeapon(Data.WeaponGradeStats weaponStats, List<Data.WeaponOption> options)
        {
            if (weaponStats != null)
            {
                attack = weaponStats.attack;
            }

            if (options != null)
            {
                foreach (var option in options)
                {
                    if (option.crit_chance > 0)
                    {
                        critChance += option.crit_chance;
                    }

                    if (option.poison_dot > 0)
                    {
                        poisonBase = option.poison_dot;
                        poisonApply = option.poison_dot;
                    }

                    if (option.fire_dot > 0)
                    {
                        fireBase = option.fire_dot;
                        fireApply = option.fire_dot;
                    }

                    if (option.enemy_vulnerability > 0)
                    {
                        // 취약점은 타겟에 적용되므로 별도 처리 필요
                    }
                }
            }
        }

        /// <summary>
        /// 카드 효과로 스탯 업데이트
        /// </summary>
        public void ApplyCardEffects(Data.CardEffects effects)
        {
            if (effects == null) return;

            attackMultiplier += effects.attack_multiplier;
            finalDamageMultiplier += effects.final_damage_multiplier;
            bossDamageMultiplier += effects.boss_damage_multiplier;
            critChance += effects.crit_chance;
            critDamageMultiplier += effects.crit_damage_multiplier;

            fireBase += effects.fire_dot_add;
            fireDamageMultiplier += effects.fire_damage_multiplier;

            poisonBase += effects.poison_dot_add;
            poisonDamageMultiplier += effects.poison_damage_multiplier;
        }
    }
}

