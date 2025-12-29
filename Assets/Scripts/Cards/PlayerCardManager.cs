using System;
using System.Collections.Generic;
using UnityEngine;
using StackAndBreak.Data;
using StackAndBreak.Player;

namespace StackAndBreak.Cards
{
    /// <summary>
    /// 플레이어의 카드 상태 관리 (카드 스택, 선택 횟수, 친화도 등)
    /// </summary>
    public class PlayerCardManager : MonoBehaviour
    {
        public static PlayerCardManager Instance { get; private set; }

        [Header("Player Reference")]
        [SerializeField] private PlayerStats playerStats;

        // 카드 스택 (stackable 카드의 현재 스택 수)
        private Dictionary<string, int> cardStacks = new Dictionary<string, int>();

        // 카드 선택 횟수 (중복 패널티 계산용)
        private Dictionary<string, int> pickedCount = new Dictionary<string, int>();

        // 빌드 친화도 (태그별)
        private Dictionary<string, float> affinity = new Dictionary<string, float>();

        // 보유한 카드 목록
        private List<string> ownedCardIds = new List<string>();

        // 무기 옵션 (카드 조건 체크용)
        private List<string> weaponOptions = new List<string>();
        private string weaponType = "";

        // 이벤트
        public event Action<string> OnCardAdded;
        public event Action<string, int> OnCardStackChanged;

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
                playerStats = GetComponent<PlayerStats>();
            }
        }

        /// <summary>
        /// 카드 추가
        /// </summary>
        public void AddCard(CardData card)
        {
            if (card == null) return;

            // 카드 ID 추가
            if (!ownedCardIds.Contains(card.card_id))
            {
                ownedCardIds.Add(card.card_id);
            }

            // 선택 횟수 증가
            if (!pickedCount.ContainsKey(card.card_id))
            {
                pickedCount[card.card_id] = 0;
            }
            pickedCount[card.card_id]++;

            // 스택 가능한 카드인 경우
            if (card.stackable)
            {
                if (!cardStacks.ContainsKey(card.card_id))
                {
                    cardStacks[card.card_id] = 0;
                }
                cardStacks[card.card_id]++;

                OnCardStackChanged?.Invoke(card.card_id, cardStacks[card.card_id]);
            }

            // 친화도 증가
            if (card.tags != null)
            {
                foreach (var tag in card.tags)
                {
                    if (!affinity.ContainsKey(tag))
                    {
                        affinity[tag] = 0f;
                    }
                    affinity[tag] += 0.1f; // 카드 선택 시 해당 태그 친화도 증가
                }
            }

            OnCardAdded?.Invoke(card.card_id);
        }

        /// <summary>
        /// 카드 조건 통과 여부 확인
        /// </summary>
        public bool PassesCondition(CardData card)
        {
            if (card.spawn_condition == null) return true;

            // 무기 옵션 조건
            if (card.spawn_condition.weapon_option_required != null && 
                card.spawn_condition.weapon_option_required.Count > 0)
            {
                foreach (var requiredOption in card.spawn_condition.weapon_option_required)
                {
                    if (!weaponOptions.Contains(requiredOption))
                    {
                        return false;
                    }
                }
            }

            // 무기 타입 조건
            if (card.spawn_condition.weapon_type_required != null && 
                card.spawn_condition.weapon_type_required.Count > 0)
            {
                if (!card.spawn_condition.weapon_type_required.Contains(weaponType))
                {
                    return false;
                }
            }

            // 스택 제한 확인
            if (card.stackable && card.max_stack > 0)
            {
                int currentStack = cardStacks.ContainsKey(card.card_id) ? cardStacks[card.card_id] : 0;
                if (currentStack >= card.max_stack)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 카드 가중치 계산
        /// </summary>
        public float CalculateCardWeight(CardData card, int stageIndex, bool needSupport = false)
        {
            if (!PassesCondition(card)) return 0f;

            // 1. Base weight
            float weight = card.spawn_weight?.baseWeight ?? 1.0f;

            // 2. Stage multiplier
            float[] stageMultipliers = GetStageMultiplier(card.category);
            int stageIdx = Mathf.Min(stageIndex, stageMultipliers.Length - 1);
            weight *= stageMultipliers[stageIdx];

            // 3. Build affinity (soft lock)
            float affinityBonus = 0f;
            if (card.tags != null)
            {
                foreach (var tag in card.tags)
                {
                    if (affinity.ContainsKey(tag))
                    {
                        affinityBonus += affinity[tag];
                    }
                }
            }
            weight *= 1f + 0.12f * affinityBonus;

            // 4. Duplicate penalty
            int picked = pickedCount.ContainsKey(card.card_id) ? pickedCount[card.card_id] : 0;
            if (card.tier == "core")
            {
                weight *= Mathf.Pow(0.6f, picked);
            }
            else
            {
                weight *= Mathf.Pow(0.95f, picked);
            }

            // 5. Team compensation
            if (card.tags != null && card.tags.Contains("support") && needSupport)
            {
                weight *= 1.3f;
            }

            return Mathf.Max(weight, 0f);
        }

        /// <summary>
        /// 스테이지별 가중치 가져오기
        /// </summary>
        private float[] GetStageMultiplier(string category)
        {
            switch (category)
            {
                case "generic":
                    return new float[] { 1.2f, 1.1f, 1.0f, 0.9f };
                case "option_boost":
                    return new float[] { 0.9f, 1.0f, 1.1f, 1.2f };
                case "role_lock":
                    return new float[] { 0.2f, 0.5f, 0.8f, 1.0f };
                case "risk_reward":
                    return new float[] { 0.2f, 0.4f, 0.7f, 1.0f };
                case "enhance":
                    return new float[] { 1.3f, 1.2f, 1.0f, 0.8f };
                default:
                    return new float[] { 1f, 1f, 1f, 1f };
            }
        }

        /// <summary>
        /// 무기 옵션 설정
        /// </summary>
        public void SetWeaponOptions(List<string> options, string type)
        {
            weaponOptions = options ?? new List<string>();
            weaponType = type ?? "";
        }

        // 프로퍼티
        public Dictionary<string, int> CardStacks => cardStacks;
        public Dictionary<string, int> PickedCount => pickedCount;
        public Dictionary<string, float> Affinity => affinity;
        public List<string> OwnedCardIds => ownedCardIds;
        public List<string> WeaponOptions => weaponOptions;
        public string WeaponType => weaponType;
    }
}

