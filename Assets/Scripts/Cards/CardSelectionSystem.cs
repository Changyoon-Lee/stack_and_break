using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using StackAndBreak.Data;
using StackAndBreak.Player;

namespace StackAndBreak.Cards
{
    /// <summary>
    /// 카드 선택 시스템 - 가중치 기반 카드 선택 로직
    /// </summary>
    public class CardSelectionSystem : MonoBehaviour
    {
        public static CardSelectionSystem Instance { get; private set; }

        [Header("References")]
        [SerializeField] private PlayerCardManager cardManager;
        [SerializeField] private PlayerStats playerStats;

        // 이벤트
        public event Action<List<CardData>> OnCardChoicesReady;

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

            if (cardManager == null)
            {
                cardManager = GetComponent<PlayerCardManager>();
            }

            if (playerStats == null)
            {
                playerStats = GetComponent<PlayerStats>();
            }
        }

        /// <summary>
        /// 카드 선택지 생성 (3개 슬롯)
        /// </summary>
        public List<CardData> RollCardChoices(bool needSupport = false)
        {
            if (DataManager.Instance == null)
            {
                Debug.LogError("DataManager not found");
                return new List<CardData>();
            }

            CardDataRoot cardDataRoot = DataManager.Instance.GetAllCardData();
            if (cardDataRoot == null || cardDataRoot.cards == null)
            {
                Debug.LogError("Card data not loaded");
                return new List<CardData>();
            }

            List<CardData> allCards = cardDataRoot.cards;
            List<CardData> enhanceCards = allCards.Where(c => c.tier == "enhance").ToList();

            // 스테이지 인덱스 계산 (레벨 기반, 0-3)
            int stageIndex = CalculateStageIndex();

            // 슬롯 1: 전체 카드 풀
            List<CardData> slot1Pool = allCards.Where(c => cardManager.PassesCondition(c)).ToList();
            CardData slot1 = WeightedPick(slot1Pool, cardManager, stageIndex, needSupport);

            // 슬롯 2: 강화 카드 전용
            List<CardData> slot2Pool = enhanceCards.Where(c => cardManager.PassesCondition(c)).ToList();
            CardData slot2 = slot2Pool.Count > 0 
                ? WeightedPick(slot2Pool, cardManager, stageIndex, needSupport)
                : null;

            // 슬롯 3: 중복 제거 + 다양성
            List<CardData> slot3Pool = allCards.Where(c =>
                c.card_id != slot1?.card_id &&
                c.card_id != slot2?.card_id &&
                cardManager.PassesCondition(c)
            ).ToList();
            CardData slot3 = slot3Pool.Count > 0
                ? WeightedPick(slot3Pool, cardManager, stageIndex, needSupport)
                : null;

            List<CardData> choices = new List<CardData>();
            if (slot1 != null) choices.Add(slot1);
            if (slot2 != null) choices.Add(slot2);
            if (slot3 != null) choices.Add(slot3);

            OnCardChoicesReady?.Invoke(choices);
            return choices;
        }

        /// <summary>
        /// 가중치 기반 랜덤 선택
        /// </summary>
        private CardData WeightedPick(List<CardData> items, PlayerCardManager manager, int stageIndex, bool needSupport)
        {
            if (items == null || items.Count == 0) return null;

            // 가중치 계산
            List<float> weights = items.Select(card => 
                manager.CalculateCardWeight(card, stageIndex, needSupport)
            ).ToList();

            // 총 가중치
            float totalWeight = weights.Sum();
            if (totalWeight <= 0f) return items[0]; // 가중치가 모두 0이면 첫 번째 반환

            // 랜덤 값
            float random = UnityEngine.Random.Range(0f, totalWeight);

            // 가중치 기반 선택
            for (int i = 0; i < items.Count; i++)
            {
                random -= weights[i];
                if (random <= 0f)
                {
                    return items[i];
                }
            }

            return items[items.Count - 1];
        }

        /// <summary>
        /// 스테이지 인덱스 계산 (레벨 기반, 0-3)
        /// </summary>
        private int CalculateStageIndex()
        {
            if (playerStats == null) return 0;

            int level = playerStats.Level;
            
            // 레벨 구간별 스테이지 인덱스
            if (level <= 5) return 0;      // 초반
            if (level <= 10) return 1;     // 중반
            if (level <= 15) return 2;     // 후반
            return 3;                      // 최종
        }
    }
}

