using System;
using UnityEngine;

namespace StackAndBreak.Cards
{
    [Serializable]
    public class CardEffect
    {
        public CardEffectType effectType;
        public float value;
        public float duration;
        public TargetType targetType;

        public CardEffect(CardEffectType type, float val, float dur = 0f, TargetType target = TargetType.Self)
        {
            effectType = type;
            value = val;
            duration = dur;
            targetType = target;
        }
    }

    public enum CardEffectType
    {
        Damage,
        Heal,
        Shield,
        AttackPower,
        Defense,
        AttackSpeed,
        StatusEffect
    }

    public enum TargetType
    {
        Self,
        Enemy,
        AllEnemies,
        AllAllies
    }
}

