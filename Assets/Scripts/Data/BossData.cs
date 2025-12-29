using System;
using System.Collections.Generic;
using UnityEngine;

namespace StackAndBreak.Data
{
    [Serializable]
    public class BossDataRoot
    {
        public List<BossData> bosses;
    }

    [Serializable]
    public class BossData
    {
        public string id;
        public string name;
        public string theme;
        public int total_time_limit;
        public List<BossPhase> phases;
        public string fail_message;
    }

    [Serializable]
    public class BossPhase
    {
        public int phase;
        public int time_limit;
        public BossStats stats;
        public BossMechanics mechanics;
    }

    [Serializable]
    public class BossStats
    {
        public float hp;
        public float shield;
        public float armor;
        public float regen_hp_per_s;
        public float regen_shield_per_s;
        public float shield_regen_delay;
    }

    [Serializable]
    public class BossMechanics
    {
        public bool hp_damage_blocked;
        public List<string> recommended;
        public float vulnerability_bonus;
        public bool regen_overload;
    }
}

