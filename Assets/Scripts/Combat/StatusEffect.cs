using System;
using UnityEngine;

namespace StackAndBreak.Combat
{
    public enum StatusEffectType
    {
        Burn,
        Poison,
        Freeze,
        Stun,
        Buff,
        Debuff
    }

    [Serializable]
    public class StatusEffect
    {
        public StatusEffectType type;
        public float duration;
        public float tickInterval;
        public float damagePerTick;
        public float modifier; // 버프/디버프 수치

        private float remainingDuration;
        private float tickTimer;

        public StatusEffect(StatusEffectType type, float duration, float tickInterval = 1f, float damagePerTick = 0f, float modifier = 0f)
        {
            this.type = type;
            this.duration = duration;
            this.tickInterval = tickInterval;
            this.damagePerTick = damagePerTick;
            this.modifier = modifier;
            this.remainingDuration = duration;
            this.tickTimer = 0f;
        }

        public bool Update(float deltaTime, CombatEntity target)
        {
            remainingDuration -= deltaTime;
            tickTimer += deltaTime;

            if (tickTimer >= tickInterval)
            {
                tickTimer = 0f;
                ApplyTick(target);
            }

            return remainingDuration > 0f;
        }

        private void ApplyTick(CombatEntity target)
        {
            if (damagePerTick > 0 && target != null)
            {
                target.TakeDamage(damagePerTick);
            }
        }

        public float GetRemainingDuration()
        {
            return remainingDuration;
        }
    }
}

