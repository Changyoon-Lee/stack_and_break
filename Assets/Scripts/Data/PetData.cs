using System;
using System.Collections.Generic;
using UnityEngine;

namespace StackAndBreak.Data
{
    [Serializable]
    public class PetDataRoot
    {
        public List<string> pet_grades;
        public List<PetData> pets;
        public PetLevelMultipliers level_multipliers;
    }

    [Serializable]
    public class PetData
    {
        public string pet_id;
        public string name;
        public string grade;
        public float base_attack;
        public float attack_speed;
        public float attack_range;
        public string description;
    }

    [Serializable]
    public class PetLevelMultipliers
    {
        public float attack_per_level;
        public float attack_speed_per_level;
        public int max_level;
    }
}

