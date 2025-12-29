using System.Collections.Generic;
using UnityEngine;
using StackAndBreak.Combat;
using StackAndBreak.Data;
using StackAndBreak.Cards;

namespace StackAndBreak.Weapons
{
    /// <summary>
    /// 무기 컨트롤러 - 무기 데이터 관리 및 AttackerStats 생성
    /// </summary>
    public class WeaponController : MonoBehaviour
    {
        [Header("Weapon Settings")]
        [SerializeField] private string weaponType = "검"; // 검, 단검, 지팡이, 둔기, 활
        [SerializeField] private string weaponGrade = "일반"; // 일반, 고급, 희귀, 영웅, 전설, 신
        [SerializeField] private Data.WeaponGradeStats currentWeaponStats;
        [SerializeField] private List<Data.WeaponOption> currentWeaponOptions;

        private AttackerStats attackerStats = new AttackerStats();
        private PlayerCardManager cardManager;

        public AttackerStats AttackerStats => attackerStats;
        public string WeaponType => weaponType;
        public List<string> WeaponOptions { get; private set; } = new List<string>();

        private void Awake()
        {
            cardManager = GetComponent<PlayerCardManager>();
            if (cardManager == null)
            {
                cardManager = GetComponentInParent<PlayerCardManager>();
            }
        }

        private void Start()
        {
            LoadWeapon();
            UpdateAttackerStats();

            // 카드 추가 시 스탯 업데이트
            if (cardManager != null)
            {
                cardManager.OnCardAdded += OnCardAdded;
            }
        }

        private void OnDestroy()
        {
            if (cardManager != null)
            {
                cardManager.OnCardAdded -= OnCardAdded;
            }
        }

        private void OnCardAdded(string cardId)
        {
            UpdateAttackerStats();
        }

        /// <summary>
        /// 무기 로드
        /// </summary>
        public void LoadWeapon(string type = null, string grade = null)
        {
            if (!string.IsNullOrEmpty(type))
            {
                weaponType = type;
            }

            if (!string.IsNullOrEmpty(grade))
            {
                weaponGrade = grade;
            }

            if (DataManager.Instance == null)
            {
                Debug.LogError("DataManager not found");
                return;
            }

            Data.WeaponDataRoot weaponData = DataManager.Instance.GetAllWeaponData();
            if (weaponData == null || weaponData.weapons == null)
            {
                Debug.LogError("Weapon data not loaded");
                return;
            }

            // 무기 타입별 데이터 가져오기
            Data.WeaponTypeData typeData = GetWeaponTypeData(weaponData, weaponType);
            if (typeData == null)
            {
                Debug.LogError($"Weapon type '{weaponType}' not found");
                return;
            }

            // 등급별 스탯 가져오기
            var statsByGrade = typeData.GetStatsByGrade();
            if (statsByGrade != null && statsByGrade.ContainsKey(weaponGrade))
            {
                currentWeaponStats = statsByGrade[weaponGrade];
                currentWeaponOptions = currentWeaponStats?.options ?? new List<Data.WeaponOption>();

                // 무기 옵션 리스트 생성
                WeaponOptions.Clear();
                if (currentWeaponOptions != null)
                {
                    foreach (var option in currentWeaponOptions)
                    {
                        if (option.crit_chance > 0) WeaponOptions.Add("crit_chance");
                        if (option.poison_dot > 0) WeaponOptions.Add("poison_dot");
                        if (option.fire_dot > 0) WeaponOptions.Add("fire_dot");
                        if (option.enemy_vulnerability > 0) WeaponOptions.Add("enemy_vulnerability");
                        if (option.ally_attack_speed_buff > 0) WeaponOptions.Add("ally_attack_speed_buff");
                    }
                }

                // PlayerCardManager에 무기 정보 전달
                if (cardManager != null)
                {
                    cardManager.SetWeaponOptions(WeaponOptions, typeData.type);
                }
            }
            else
            {
                Debug.LogError($"Weapon grade '{weaponGrade}' not found for type '{weaponType}'");
            }

            UpdateAttackerStats();
        }

        /// <summary>
        /// 무기 타입 데이터 가져오기
        /// </summary>
        private Data.WeaponTypeData GetWeaponTypeData(Data.WeaponDataRoot weaponData, string type)
        {
            if (weaponData.weapons == null) return null;

            switch (type)
            {
                case "검": return weaponData.weapons.검;
                case "단검": return weaponData.weapons.단검;
                case "지팡이": return weaponData.weapons.지팡이;
                case "둔기": return weaponData.weapons.둔기;
                case "활": return weaponData.weapons.활;
                default: return null;
            }
        }

        /// <summary>
        /// AttackerStats 업데이트 (무기 + 카드 효과)
        /// </summary>
        public void UpdateAttackerStats()
        {
            attackerStats = new AttackerStats();

            // 무기 스탯 초기화
            if (currentWeaponStats != null)
            {
                attackerStats.InitializeFromWeapon(currentWeaponStats, currentWeaponOptions);
            }

            // 카드 효과 적용
            if (cardManager != null && DataManager.Instance != null)
            {
                var ownedCards = cardManager.OwnedCardIds;
                foreach (var cardId in ownedCards)
                {
                    var card = DataManager.Instance.GetCardData(cardId);
                    if (card != null && card.effects != null)
                    {
                        attackerStats.ApplyCardEffects(card.effects);
                    }
                }
            }
        }

        /// <summary>
        /// 무기 변경
        /// </summary>
        public void ChangeWeapon(string type, string grade)
        {
            LoadWeapon(type, grade);
        }
    }
}

