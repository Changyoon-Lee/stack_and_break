using UnityEngine;
using StackAndBreak.Data;
using StackAndBreak.Player;
using StackAndBreak.Inventory;

namespace StackAndBreak.Cards
{
    /// <summary>
    /// 카드 효과 적용 시스템
    /// </summary>
    public class CardEffectApplier : MonoBehaviour
    {
        public static CardEffectApplier Instance { get; private set; }

        [Header("References")]
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private PlayerController playerController;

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

            if (playerStats == null)
            {
                playerStats = FindObjectOfType<PlayerStats>();
            }

            if (playerController == null)
            {
                playerController = FindObjectOfType<PlayerController>();
            }
        }

        /// <summary>
        /// 카드 효과 적용
        /// </summary>
        public void ApplyCard(CardData card)
        {
            if (card == null || card.effects == null) return;

            if (playerStats == null) return;

            // 즉시 적용 모드
            if (card.apply_mode != null && card.apply_mode.Contains("immediate"))
            {
                ApplyImmediateEffects(card);
            }

            // 저장 모드
            if (card.apply_mode != null && card.apply_mode.Contains("store"))
            {
                StoreCard(card);
            }
        }

        /// <summary>
        /// 즉시 효과 적용
        /// </summary>
        private void ApplyImmediateEffects(CardData card)
        {
            CardEffects effects = card.effects;

            // 공격력 증가
            if (effects.attack_multiplier != 0)
            {
                float attackMod = playerStats.GetAttackPower() * effects.attack_multiplier;
                playerStats.AddModifier(attackMod, 0f, 0f);
            }

            // 공격 속도 증가
            if (effects.attack_speed_multiplier != 0)
            {
                float speedMod = playerStats.GetAttackSpeed() * effects.attack_speed_multiplier;
                playerStats.AddModifier(0f, 0f, speedMod);
            }

            // 치명타 확률 (별도 시스템 필요)
            if (effects.crit_chance != 0)
            {
                // TODO: 치명타 시스템 구현
            }

            // 최대 HP 증가
            if (effects.max_hp_multiplier != 0 && playerController != null)
            {
                float hpIncrease = playerController.MaxHP * effects.max_hp_multiplier;
                playerController.Heal(hpIncrease);
            }

            // TODO: 다른 효과들도 구현
        }

        /// <summary>
        /// 카드 저장 (인벤토리에)
        /// </summary>
        private void StoreCard(CardData card)
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.StoreCard(card);
            }
        }

        /// <summary>
        /// 카드 효과 제거
        /// </summary>
        public void RemoveCard(CardData card)
        {
            if (card == null || card.effects == null) return;
            if (playerStats == null) return;

            CardEffects effects = card.effects;

            // 적용했던 효과 제거
            if (effects.attack_multiplier != 0)
            {
                float attackMod = playerStats.GetAttackPower() * effects.attack_multiplier;
                playerStats.RemoveModifier(attackMod, 0f, 0f);
            }

            if (effects.attack_speed_multiplier != 0)
            {
                float speedMod = playerStats.GetAttackSpeed() * effects.attack_speed_multiplier;
                playerStats.RemoveModifier(0f, 0f, speedMod);
            }
        }
    }
}

