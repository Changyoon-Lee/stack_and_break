using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Data;
using StackAndBreak.UI;
using StackAndBreak.Cards;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 카드 선택 UI - 3개 슬롯으로 카드 선택
    /// </summary>
    public class CardSelectionUI : UIPanel
    {
        [Header("UI References")]
        [SerializeField] private GameObject cardSelectionPanel;
        [SerializeField] private Transform slot1Container;
        [SerializeField] private Transform slot2Container;
        [SerializeField] private Transform slot3Container;
        [SerializeField] private GameObject cardItemPrefab;
        [SerializeField] private Text slot1Label;
        [SerializeField] private Text slot2Label;
        [SerializeField] private Text slot3Label;
        [SerializeField] private Button skipButton;

        private List<Data.CardData> currentChoices = new List<Data.CardData>();
        private Data.CardData selectedCard = null;
        private System.Action<Data.CardData> onCardSelectedCallback;

        protected override void Awake()
        {
            base.Awake();
            startVisible = false;
            pauseGameWhenVisible = true;

            if (cardSelectionPanel != null)
            {
                cardSelectionPanel.SetActive(false);
            }

            if (skipButton != null)
            {
                skipButton.onClick.AddListener(OnSkipClicked);
            }

            if (slot1Label != null)
            {
                slot1Label.text = "일반 카드";
            }

            if (slot2Label != null)
            {
                slot2Label.text = "강화 카드";
            }

            if (slot3Label != null)
            {
                slot3Label.text = "추가 선택";
            }
        }

        /// <summary>
        /// 카드 선택지 표시
        /// </summary>
        public void ShowCardChoices(List<Data.CardData> choices, System.Action<Data.CardData> onSelected = null)
        {
            if (choices == null || choices.Count == 0)
            {
                Debug.LogWarning("No card choices provided");
                return;
            }

            currentChoices = choices;
            onCardSelectedCallback = onSelected;

            ClearCardSlots();
            DisplayCards(choices);

            Show();
        }

        /// <summary>
        /// 카드 표시
        /// </summary>
        private void DisplayCards(List<Data.CardData> choices)
        {
            if (cardItemPrefab == null) return;

            // 슬롯 1
            if (choices.Count > 0 && slot1Container != null)
            {
                CreateCardItem(choices[0], slot1Container, 0);
            }

            // 슬롯 2
            if (choices.Count > 1 && slot2Container != null)
            {
                CreateCardItem(choices[1], slot2Container, 1);
            }

            // 슬롯 3
            if (choices.Count > 2 && slot3Container != null)
            {
                CreateCardItem(choices[2], slot3Container, 2);
            }
        }

        /// <summary>
        /// 카드 아이템 생성
        /// </summary>
        private void CreateCardItem(Data.CardData card, Transform parent, int slotIndex)
        {
            if (card == null || parent == null) return;

            GameObject cardObj = Instantiate(cardItemPrefab, parent);
            CardItemUI cardUI = cardObj.GetComponent<CardItemUI>();

            if (cardUI != null)
            {
                cardUI.Setup(card, () => OnCardClicked(card, slotIndex));
            }
        }

        /// <summary>
        /// 카드 클릭 처리
        /// </summary>
        private void OnCardClicked(Data.CardData card, int slotIndex)
        {
            selectedCard = card;
            ConfirmSelection();
        }

        /// <summary>
        /// 선택 확인
        /// </summary>
        private void ConfirmSelection()
        {
            if (selectedCard != null)
            {
                // 카드 추가
                if (PlayerCardManager.Instance != null)
                {
                    PlayerCardManager.Instance.AddCard(selectedCard);
                }

                // 카드 효과 적용
                if (CardEffectApplier.Instance != null)
                {
                    CardEffectApplier.Instance.ApplyCard(selectedCard);
                }

                onCardSelectedCallback?.Invoke(selectedCard);
            }

            Hide();
        }

        /// <summary>
        /// 스킵 버튼 클릭
        /// </summary>
        private void OnSkipClicked()
        {
            selectedCard = null;
            ConfirmSelection();
        }

        /// <summary>
        /// 슬롯 초기화
        /// </summary>
        private void ClearCardSlots()
        {
            ClearContainer(slot1Container);
            ClearContainer(slot2Container);
            ClearContainer(slot3Container);
        }

        private void ClearContainer(Transform container)
        {
            if (container == null) return;

            foreach (Transform child in container)
            {
                Destroy(child.gameObject);
            }
        }

        public override void Show()
        {
            base.Show();
            if (cardSelectionPanel != null)
            {
                cardSelectionPanel.SetActive(true);
            }
        }

        public override void Hide()
        {
            base.Hide();
            if (cardSelectionPanel != null)
            {
                cardSelectionPanel.SetActive(false);
            }
            selectedCard = null;
            currentChoices.Clear();
        }
    }
}
