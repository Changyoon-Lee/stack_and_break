using UnityEngine;
using StackAndBreak.Player;
using StackAndBreak.Combat;
using StackAndBreak.Data;

namespace StackAndBreak.Cards
{
    public class CardResolver : MonoBehaviour
    {
        public void ResolveCard(Data.CardData card)
        {
            if (card == null || card.effects == null) return;

            // CardEffects를 CardEffect로 변환하여 처리
            // 실제 구현은 CardEffectApplier를 사용하는 것이 더 적합
            CardEffectApplier.Instance?.ApplyCard(card);
        }

        private void ApplyEffect(CardEffect effect, Data.CardData card)
        {
            switch (effect.effectType)
            {
                case CardEffectType.Damage:
                    ApplyDamage(effect);
                    break;
                case CardEffectType.Heal:
                    ApplyHeal(effect);
                    break;
                case CardEffectType.Shield:
                    ApplyShield(effect);
                    break;
                case CardEffectType.AttackPower:
                    ApplyStatModifier(effect);
                    break;
                case CardEffectType.Defense:
                    ApplyStatModifier(effect);
                    break;
                case CardEffectType.AttackSpeed:
                    ApplyStatModifier(effect);
                    break;
                case CardEffectType.StatusEffect:
                    ApplyStatusEffect(effect);
                    break;
            }
        }

        private void ApplyDamage(CardEffect effect)
        {
            // 데미지 적용 로직
            if (effect.targetType == TargetType.Enemy || effect.targetType == TargetType.AllEnemies)
            {
                // 적에게 데미지
            }
        }

        private void ApplyHeal(CardEffect effect)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.Heal(effect.value);
            }
        }

        private void ApplyShield(CardEffect effect)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.AddShield(effect.value);
            }
        }

        private void ApplyStatModifier(CardEffect effect)
        {
            PlayerStats playerStats = FindObjectOfType<PlayerStats>();
            if (playerStats != null)
            {
                float attackMod = effect.effectType == CardEffectType.AttackPower ? effect.value : 0f;
                float defenseMod = effect.effectType == CardEffectType.Defense ? effect.value : 0f;
                float speedMod = effect.effectType == CardEffectType.AttackSpeed ? effect.value : 0f;

                playerStats.AddModifier(attackMod, defenseMod, speedMod);
            }
        }

        private void ApplyStatusEffect(CardEffect effect)
        {
            // 상태 효과 적용 로직
        }
    }
}

