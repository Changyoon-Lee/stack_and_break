using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Inventory;
using StackAndBreak.Data;
using StackAndBreak.Pets;
using StackAndBreak.UI;
using StackAndBreak.Player;
using StackAndBreak.Weapons;
using StackAndBreak.Entities.Box;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 인벤토리 UI - I 키로 열기/닫기
    /// </summary>
    public class InventoryUI : UIPanel
    {
        [Header("UI References")]
        [SerializeField] private KeyCode toggleKey = KeyCode.I;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private Transform weaponTab;
        [SerializeField] private Transform cardTab;
        [SerializeField] private Transform petTab;
        [SerializeField] private Button weaponTabButton;
        [SerializeField] private Button cardTabButton;
        [SerializeField] private Button petTabButton;
        [SerializeField] private GameObject weaponItemPrefab;
        [SerializeField] private GameObject cardItemPrefab;
        [SerializeField] private GameObject petItemPrefab;
        [SerializeField] private Transform weaponContainer;
        [SerializeField] private Transform cardContainer;
        [SerializeField] private Transform petContainer;

        private InventoryTab currentTab = InventoryTab.Weapon;
        private List<GameObject> weaponItemInstances = new List<GameObject>();
        private List<GameObject> cardItemInstances = new List<GameObject>();
        private List<GameObject> petItemInstances = new List<GameObject>();

        private enum InventoryTab
        {
            Weapon,
            Card,
            Pet
        }

        protected override void Awake()
        {
            base.Awake();
            startVisible = false;
            pauseGameWhenVisible = true;
        }

        private void Start()
        {
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(false);
            }

            InitializeTabs();
            ShowTab(InventoryTab.Weapon);
        }

        private void Update()
        {
            // I 키로 토글
            if (Input.GetKeyDown(toggleKey))
            {
                Toggle();
            }
        }

        private void InitializeTabs()
        {
            if (weaponTabButton != null)
            {
                weaponTabButton.onClick.AddListener(() => ShowTab(InventoryTab.Weapon));
            }

            if (cardTabButton != null)
            {
                cardTabButton.onClick.AddListener(() => ShowTab(InventoryTab.Card));
            }

            if (petTabButton != null)
            {
                petTabButton.onClick.AddListener(() => ShowTab(InventoryTab.Pet));
            }
        }

        public override void Show()
        {
            base.Show();
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(true);
            }
            RefreshCurrentTab();
        }

        public override void Hide()
        {
            base.Hide();
            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(false);
            }
        }

        /// <summary>
        /// 탭 전환
        /// </summary>
        private void ShowTab(InventoryTab tab)
        {
            currentTab = tab;

            // 탭 UI 활성화/비활성화
            SetTabActive(weaponTab, tab == InventoryTab.Weapon);
            SetTabActive(cardTab, tab == InventoryTab.Card);
            SetTabActive(petTab, tab == InventoryTab.Pet);

            RefreshCurrentTab();
        }

        private void SetTabActive(Transform tabTransform, bool active)
        {
            if (tabTransform != null)
            {
                tabTransform.gameObject.SetActive(active);
            }
        }

        /// <summary>
        /// 현재 탭 새로고침
        /// </summary>
        private void RefreshCurrentTab()
        {
            switch (currentTab)
            {
                case InventoryTab.Weapon:
                    RefreshWeaponTab();
                    break;
                case InventoryTab.Card:
                    RefreshCardTab();
                    break;
                case InventoryTab.Pet:
                    RefreshPetTab();
                    break;
            }
        }

        /// <summary>
        /// 무기 탭 새로고침
        /// </summary>
        private void RefreshWeaponTab()
        {
            if (weaponContainer == null || weaponItemPrefab == null) return;

            ClearContainer(weaponContainer, weaponItemInstances);

            if (InventoryManager.Instance != null)
            {
                var weapons = InventoryManager.Instance.Weapons;
                var equippedWeapon = InventoryManager.Instance.GetEquippedWeapon();

                foreach (var weapon in weapons)
                {
                    GameObject itemObj = Instantiate(weaponItemPrefab, weaponContainer);
                    weaponItemInstances.Add(itemObj);

                    WeaponItemUI itemUI = itemObj.GetComponent<WeaponItemUI>();
                    if (itemUI != null)
                    {
                        itemUI.Setup(weapon, weapon == equippedWeapon, OnWeaponEquipClicked);
                    }
                }
            }
        }

        /// <summary>
        /// 카드 탭 새로고침
        /// </summary>
        private void RefreshCardTab()
        {
            if (cardContainer == null || cardItemPrefab == null) return;

            ClearContainer(cardContainer, cardItemInstances);

            if (InventoryManager.Instance != null)
            {
                var storedCards = InventoryManager.Instance.StoredCards;

                foreach (var cardItem in storedCards)
                {
                    GameObject itemObj = Instantiate(cardItemPrefab, cardContainer);
                    cardItemInstances.Add(itemObj);

                    StoredCardItemUI itemUI = itemObj.GetComponent<StoredCardItemUI>();
                    if (itemUI != null)
                    {
                        itemUI.Setup(cardItem, OnCardUseClicked);
                    }
                }
            }
        }

        /// <summary>
        /// 펫 탭 새로고침
        /// </summary>
        private void RefreshPetTab()
        {
            if (petContainer == null || petItemPrefab == null) return;

            ClearContainer(petContainer, petItemInstances);

            if (PetInventory.Instance != null)
            {
                var allPets = PetInventory.Instance.GetAllPets();

                foreach (var kvp in allPets)
                {
                    if (kvp.Value > 0)
                    {
                        GameObject itemObj = Instantiate(petItemPrefab, petContainer);
                        petItemInstances.Add(itemObj);

                        PetItemUI itemUI = itemObj.GetComponent<PetItemUI>();
                        if (itemUI != null)
                        {
                            itemUI.Setup(kvp.Key, kvp.Value, OnPetSpawnClicked);
                        }
                    }
                }
            }
        }

        private void ClearContainer(Transform container, List<GameObject> instances)
        {
            foreach (var item in instances)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }
            instances.Clear();
        }

        /// <summary>
        /// 무기 장착 버튼 클릭
        /// </summary>
        private void OnWeaponEquipClicked(WeaponItem weapon)
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.EquipWeapon(weapon);

                // WeaponController에 적용
                PlayerController player = FindObjectOfType<PlayerController>();
                if (player != null && player.IsLocalPlayer)
                {
                    WeaponController weaponController = player.GetComponent<WeaponController>();
                    if (weaponController != null)
                    {
                        weaponController.ChangeWeapon(weapon.weaponType, weapon.weaponGrade);
                        weaponController.UpdateAttackerStats();
                    }
                }

                RefreshWeaponTab();
            }
        }

        /// <summary>
        /// 카드 사용 버튼 클릭
        /// </summary>
        private void OnCardUseClicked(CardItem cardItem)
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.UseStoredCard(cardItem);
                RefreshCardTab();
            }
        }

        /// <summary>
        /// 펫 스폰 버튼 클릭
        /// </summary>
        private void OnPetSpawnClicked(string grade, int count)
        {
            if (PetInventory.Instance != null && PetInventory.Instance.UsePet(grade, 1))
            {
                // 등급에 맞는 펫 ID 가져오기
                string petId = BoxRewardSystem.GetPetIdByGrade(grade);
                if (!string.IsNullOrEmpty(petId))
                {
                    PlayerController player = FindObjectOfType<PlayerController>();
                    if (player != null && player.IsLocalPlayer)
                    {
                        PetManager.Instance?.SpawnPet(petId, player);
                    }
                }

                RefreshPetTab();
            }
        }
    }
}

