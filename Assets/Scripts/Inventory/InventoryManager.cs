using System;
using System.Collections.Generic;
using UnityEngine;
using StackAndBreak.Data;
using StackAndBreak.Cards;

namespace StackAndBreak.Inventory
{
    /// <summary>
    /// 인벤토리 관리 시스템 - 무기, 카드 저장
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        [Header("Inventory Settings")]
        [SerializeField] private int maxWeaponSlots = 10;
        [SerializeField] private int maxCardSlots = 50;

        private List<WeaponItem> weapons = new List<WeaponItem>();
        private List<CardItem> storedCards = new List<CardItem>(); // 저장 가능한 카드만
        private WeaponItem equippedWeapon;

        // 이벤트
        public event Action<WeaponItem> OnWeaponAdded;
        public event Action<WeaponItem> OnWeaponEquipped;
        public event Action<CardItem> OnCardStored;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 무기 추가
        /// </summary>
        public bool AddWeapon(WeaponItem weapon)
        {
            if (weapons.Count >= maxWeaponSlots)
            {
                Debug.LogWarning("Weapon inventory is full");
                return false;
            }

            weapons.Add(weapon);
            OnWeaponAdded?.Invoke(weapon);
            return true;
        }

        /// <summary>
        /// 무기 장착
        /// </summary>
        public void EquipWeapon(WeaponItem weapon)
        {
            if (!weapons.Contains(weapon))
            {
                Debug.LogWarning("Weapon not in inventory");
                return;
            }

            equippedWeapon = weapon;
            OnWeaponEquipped?.Invoke(weapon);
        }

        /// <summary>
        /// 카드 저장 (강화 카드 등 저장 가능한 카드)
        /// </summary>
        public bool StoreCard(Data.CardData card)
        {
            // 저장 가능한 카드인지 확인
            if (card.apply_mode == null || !card.apply_mode.Contains("store"))
            {
                Debug.LogWarning($"Card {card.card_id} cannot be stored");
                return false;
            }

            if (storedCards.Count >= maxCardSlots)
            {
                Debug.LogWarning("Card inventory is full");
                return false;
            }

            CardItem cardItem = new CardItem { cardData = card };
            storedCards.Add(cardItem);
            OnCardStored?.Invoke(cardItem);
            return true;
        }

        /// <summary>
        /// 저장된 카드 사용
        /// </summary>
        public bool UseStoredCard(CardItem cardItem)
        {
            if (!storedCards.Contains(cardItem))
            {
                return false;
            }

            storedCards.Remove(cardItem);
            // 카드 효과 적용
            CardEffectApplier.Instance?.ApplyCard(cardItem.cardData);
            return true;
        }

        // 프로퍼티
        public List<WeaponItem> Weapons => weapons;
        public List<CardItem> StoredCards => storedCards;
        public WeaponItem GetEquippedWeapon() => equippedWeapon;
    }

    /// <summary>
    /// 무기 아이템
    /// </summary>
    [Serializable]
    public class WeaponItem
    {
        public string weaponType;
        public string weaponGrade;
        public DateTime obtainedAt;

        public WeaponItem()
        {
            obtainedAt = DateTime.Now;
        }
    }

    /// <summary>
    /// 카드 아이템
    /// </summary>
    [Serializable]
    public class CardItem
    {
        public Data.CardData cardData;
        public DateTime storedAt;

        public CardItem()
        {
            storedAt = DateTime.Now;
        }
    }
}

