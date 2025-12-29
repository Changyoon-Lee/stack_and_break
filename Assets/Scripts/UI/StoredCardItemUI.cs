using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Inventory;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 저장된 카드 아이템 UI
    /// </summary>
    public class StoredCardItemUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text cardNameText;
        [SerializeField] private Text cardDescriptionText;
        [SerializeField] private Image cardIcon;
        [SerializeField] private Button useButton;

        private CardItem cardItem;
        private System.Action<CardItem> onUseCallback;

        public void Setup(CardItem card, System.Action<CardItem> onUse)
        {
            cardItem = card;
            onUseCallback = onUse;

            if (cardItem.cardData == null) return;

            if (cardNameText != null)
            {
                cardNameText.text = cardItem.cardData.name;
            }

            if (cardDescriptionText != null)
            {
                cardDescriptionText.text = GetCardDescription(cardItem.cardData);
            }

            if (useButton != null)
            {
                useButton.onClick.RemoveAllListeners();
                useButton.onClick.AddListener(() => onUseCallback?.Invoke(card));
            }
        }

        private string GetCardDescription(Data.CardData card)
        {
            if (card.effects == null) return "";

            System.Collections.Generic.List<string> effects = new System.Collections.Generic.List<string>();

            if (card.effects.attack_multiplier != 0)
            {
                effects.Add($"공격력 +{card.effects.attack_multiplier * 100:F0}%");
            }

            if (card.effects.attack_speed_multiplier != 0)
            {
                effects.Add($"공격 속도 +{card.effects.attack_speed_multiplier * 100:F0}%");
            }

            return string.Join("\n", effects);
        }
    }
}

