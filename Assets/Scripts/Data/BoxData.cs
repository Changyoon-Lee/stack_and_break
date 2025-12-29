using System;
using System.Collections.Generic;
using UnityEngine;

namespace StackAndBreak.Data
{
    [Serializable]
    public class BoxDataRoot
    {
        public List<BoxLevelData> box_levels;
    }

    [Serializable]
    public class BoxLevelData
    {
        public int level;
        public float hp;
        public float maxHp;
        public float shield;
        public float maxShield;
        public float armor;
        public float vulnerability;
        public float regenHpPerSec;
        public float regenShieldPerSec;
        public float shieldRegenDelay;
        public float expReward;
        public float keyDropChance;
        public float weaponDropChance;
        public float petDropChance;
    }
}

