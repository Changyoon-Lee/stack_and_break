using System;
using System.Collections.Generic;
using UnityEngine;

namespace StackAndBreak.Data
{
    [Serializable]
    public class WeaponDataRoot
    {
        public List<string> grades;
        public WeaponDataDict weapons;
    }

    [Serializable]
    public class WeaponDataDict
    {
        public WeaponTypeData 검;
        public WeaponTypeData 단검;
        public WeaponTypeData 지팡이;
        public WeaponTypeData 둔기;
        public WeaponTypeData 활;
    }

    [Serializable]
    public class WeaponTypeData
    {
        public string type;
        public string description;
        public Dictionary<string, WeaponGradeStats> stats_by_grade;

        // JsonUtility는 Dictionary를 지원하지 않으므로 별도 처리 필요
        [SerializeField]
        private List<WeaponGradeStatsSerializable> stats_by_grade_list;

        public Dictionary<string, WeaponGradeStats> GetStatsByGrade()
        {
            if (stats_by_grade != null) return stats_by_grade;
            
            stats_by_grade = new Dictionary<string, WeaponGradeStats>();
            if (stats_by_grade_list != null)
            {
                foreach (var item in stats_by_grade_list)
                {
                    stats_by_grade[item.grade] = item.stats;
                }
            }
            return stats_by_grade;
        }
    }

    [Serializable]
    public class WeaponGradeStats
    {
        public float attack;
        public float attack_speed;
        public List<WeaponOption> options;
    }

    [Serializable]
    public class WeaponOption
    {
        public float crit_chance;
        public float poison_dot;
        public float fire_dot;
        public float charge_multiplier;
        public float enemy_vulnerability;
        public float ally_attack_speed_buff;
    }

    [Serializable]
    public class WeaponGradeStatsSerializable
    {
        public string grade;
        public WeaponGradeStats stats;
    }
}

