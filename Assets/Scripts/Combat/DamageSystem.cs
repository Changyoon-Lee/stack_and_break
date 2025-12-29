using System;
using UnityEngine;

namespace StackAndBreak.Combat
{
    /// <summary>
    /// 데미지 계산 및 적용 시스템
    /// </summary>
    public class DamageSystem : MonoBehaviour
    {
        public static DamageSystem Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 물리 공격 데미지 적용
        /// </summary>
        public void ApplyPhysicalHit(AttackerStats attacker, TargetStats target, bool isBoss = false)
        {
            if (target == null) return;

            // 기본 데미지 계산
            float damage = attacker.attack *
                          (1f + attacker.attackMultiplier) *
                          (1f + (isBoss ? attacker.bossDamageMultiplier : 0f)) *
                          (1f + attacker.finalDamageMultiplier);

            // 치명타 체크
            if (UnityEngine.Random.value < attacker.critChance / 100f)
            {
                damage *= (1f + attacker.critDamageMultiplier);
            }

            // 취약점 적용
            damage *= (1f + target.vulnerability);

            // 방어력 적용 (평탄 감소)
            damage = Mathf.Max(0f, damage - target.armor);

            // Shield 우선 데미지 적용
            ApplyDamageShieldFirst(target, damage);

            // Fire 스택 적용
            if (attacker.fireApply > 0)
            {
                target.fireStacks += Mathf.RoundToInt(attacker.fireApply);
            }

            // Poison 스택 적용
            if (attacker.poisonApply > 0)
            {
                target.poisonStacks += Mathf.RoundToInt(attacker.poisonApply);
            }
        }

        /// <summary>
        /// Shield 우선 데미지 적용
        /// </summary>
        public void ApplyDamageShieldFirst(TargetStats target, float damage)
        {
            float toShield = Mathf.Min(target.shield, damage);
            target.shield -= toShield;

            float remain = damage - toShield;
            if (remain > 0)
            {
                target.hp -= remain;
                target.hp = Mathf.Max(0f, target.hp);
            }

            target.lastDamagedAt = DateTime.Now;
        }

        /// <summary>
        /// HP만 데미지 적용 (Poison용)
        /// </summary>
        public void ApplyDamageHpOnly(TargetStats target, float damage)
        {
            target.hp -= damage;
            target.hp = Mathf.Max(0f, target.hp);
            target.lastDamagedAt = DateTime.Now;
        }

        /// <summary>
        /// Fire DOT 처리 (0.5초 틱)
        /// </summary>
        public void ProcessFireDot(AttackerStats attacker, TargetStats target)
        {
            if (target == null || target.fireStacks <= 0) return;

            float damage = attacker.fireBase *
                          target.fireStacks *
                          (1f + attacker.fireDamageMultiplier) *
                          (1f + target.vulnerability);

            ApplyDamageShieldFirst(target, damage);

            // Fire 스택 감소
            target.fireStacks = Mathf.Max(0, target.fireStacks - 1);
        }

        /// <summary>
        /// Poison DOT 처리 (1초 틱)
        /// </summary>
        public void ProcessPoisonDot(AttackerStats attacker, TargetStats target)
        {
            if (target == null || target.poisonStacks <= 0) return;

            float damage = attacker.poisonBase *
                          target.poisonStacks *
                          (1f + attacker.poisonDamageMultiplier) *
                          (1f + target.vulnerability);

            // Poison은 Shield 무시
            ApplyDamageHpOnly(target, damage);

            // Poison 스택 감소
            target.poisonStacks = Mathf.Max(0, target.poisonStacks - 1);
        }

        /// <summary>
        /// 재생 업데이트
        /// </summary>
        public void UpdateRegen(TargetStats target, float deltaTimeSec)
        {
            if (target == null) return;

            DateTime now = DateTime.Now;
            TimeSpan timeSinceDamage = now - target.lastDamagedAt;
            bool recentlyDamaged = timeSinceDamage.TotalSeconds < target.shieldRegenDelay;

            // Shield 재생 (딜레이 후)
            if (!recentlyDamaged && target.regenShieldPerSec > 0)
            {
                target.shield += target.regenShieldPerSec * deltaTimeSec;
                target.shield = Mathf.Min(target.shield, target.maxShield);
            }

            // HP 재생
            if (target.regenHpPerSec > 0)
            {
                target.hp += target.regenHpPerSec * deltaTimeSec;
                target.hp = Mathf.Min(target.hp, target.maxHp);
            }
        }
    }
}
