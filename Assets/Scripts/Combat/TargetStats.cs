using System;
using UnityEngine;

namespace StackAndBreak.Combat
{
    /// <summary>
    /// 타겟 스탯 (상자/보스)
    /// </summary>
    [System.Serializable]
    public class TargetStats
    {
        public float hp;
        public float maxHp;
        public float shield;
        public float maxShield;
        public float armor;
        public float vulnerability; // 0.0 ~
        public float regenHpPerSec;
        public float regenShieldPerSec;
        public float shieldRegenDelay; // 초
        public DateTime lastDamagedAt;
        public int fireStacks;
        public int poisonStacks;

        public TargetStats()
        {
            lastDamagedAt = DateTime.MinValue;
        }

        /// <summary>
        /// JSON 데이터로부터 초기화
        /// </summary>
        public void InitializeFromData(Data.BoxLevelData data)
        {
            if (data == null) return;

            hp = data.hp;
            maxHp = data.maxHp;
            shield = data.shield;
            maxShield = data.maxShield;
            armor = data.armor;
            vulnerability = data.vulnerability;
            regenHpPerSec = data.regenHpPerSec;
            regenShieldPerSec = data.regenShieldPerSec;
            shieldRegenDelay = data.shieldRegenDelay;
        }

        /// <summary>
        /// 보스 데이터로부터 초기화
        /// </summary>
        public void InitializeFromBossData(Data.BossStats data)
        {
            if (data == null) return;

            hp = data.hp;
            maxHp = data.hp;
            shield = data.shield;
            maxShield = data.shield;
            armor = data.armor;
            regenHpPerSec = data.regen_hp_per_s;
            regenShieldPerSec = data.regen_shield_per_s;
            shieldRegenDelay = data.shield_regen_delay;
        }
    }
}

