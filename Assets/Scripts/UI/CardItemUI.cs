using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Data;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 카드 아이템 UI
    /// </summary>
    public class CardItemUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text cardNameText;
        [SerializeField] private Text cardDescriptionText;
        [SerializeField] private Text cardCategoryText;
        [SerializeField] private Text cardTagsText;
        [SerializeField] private Image cardIcon;
        [SerializeField] private Button selectButton;
        [SerializeField] private GameObject stackableIndicator;

        private CardData cardData;
        private System.Action onSelectCallback;

        public void Setup(CardData card, System.Action onSelect)
        {
            cardData = card;
            onSelectCallback = onSelect;

            if (card == null) return;

            // 카드 이름
            if (cardNameText != null)
            {
                cardNameText.text = card.name;
            }

            // 카드 설명 (효과 기반)
            if (cardDescriptionText != null)
            {
                cardDescriptionText.text = GetCardDescription(card);
            }

            // 카테고리
            if (cardCategoryText != null)
            {
                cardCategoryText.text = card.category;
            }

            // 태그
            if (cardTagsText != null && card.tags != null)
            {
                cardTagsText.text = string.Join(", ", card.tags);
            }

            // 스택 가능 표시
            if (stackableIndicator != null)
            {
                stackableIndicator.SetActive(card.stackable);
            }

            // 선택 버튼
            if (selectButton != null)
            {
                selectButton.onClick.RemoveAllListeners();
                selectButton.onClick.AddListener(() => onSelectCallback?.Invoke());
            }
        }

        /// <summary>
        /// 카드 설명 생성
        /// </summary>
        private string GetCardDescription(CardData card)
        {
            if (card.effects == null) return "";

            List<string> effects = new List<string>();

            if (card.effects.attack_multiplier != 0)
            {
                effects.Add($"공격력 +{card.effects.attack_multiplier * 100:F0}%");
            }

            if (card.effects.attack_speed_multiplier != 0)
            {
                effects.Add($"공격 속도 +{card.effects.attack_speed_multiplier * 100:F0}%");
            }

            if (card.effects.crit_chance != 0)
            {
                effects.Add($"치명타 확률 +{card.effects.crit_chance:F0}%");
            }

            if (card.effects.boss_damage_multiplier != 0)
            {
                effects.Add($"보스 데미지 +{card.effects.boss_damage_multiplier * 100:F0}%");
            }

            if (card.effects.poison_dot_add != 0)
            {
                effects.Add($"독 데미지 +{card.effects.poison_dot_add:F0}");
            }

            if (card.effects.fire_dot_add != 0)
            {
                effects.Add($"화염 데미지 +{card.effects.fire_dot_add:F0}");
            }

            return string.Join("\n", effects);
        }
    }
}

