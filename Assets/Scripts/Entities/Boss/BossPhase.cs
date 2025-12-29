using UnityEngine;

namespace StackAndBreak.Entities.Boss
{
    [System.Serializable]
    public class BossPhase
    {
        public string phaseName;
        [Range(0f, 1f)] public float triggerHPPercentage;
        public float attackSpeedMultiplier = 1f;
        public float damageMultiplier = 1f;
        public GameObject[] phasePatterns;
    }
}

