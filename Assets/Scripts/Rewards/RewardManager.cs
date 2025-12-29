using UnityEngine;
using StackAndBreak.Entities.Box;
using StackAndBreak.Player;
using StackAndBreak.Weapons;
using StackAndBreak.Inventory;
using StackAndBreak.Pets;

namespace StackAndBreak.Rewards
{
    /// <summary>
    /// 보상 관리 시스템
    /// </summary>
    public class RewardManager : MonoBehaviour
    {
        public static RewardManager Instance { get; private set; }

        [Header("Prefabs")]
        [SerializeField] private GameObject rewardDropPrefab;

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
        }

        /// <summary>
        /// 보상 드롭 생성
        /// </summary>
        public void DropReward(BoxReward reward, Vector2 position, PlayerController player)
        {
            if (rewardDropPrefab == null)
            {
                Debug.LogError("RewardDrop prefab not assigned!");
                return;
            }

            GameObject dropObj = Instantiate(rewardDropPrefab, position, Quaternion.identity);
            RewardDrop rewardDrop = dropObj.GetComponent<RewardDrop>();

            if (rewardDrop != null)
            {
                rewardDrop.Initialize(reward, position, player);
            }
        }

        /// <summary>
        /// 보상 지급
        /// </summary>
        public void GiveReward(BoxReward reward, PlayerController player)
        {
            if (player == null || player.Stats == null) return;

            // 경험치는 확정 지급
            player.Stats.AddExperience(reward.expReward);

            // 드롭 보상 지급
            switch (reward.rewardType)
            {
                case BoxRewardSystem.RewardType.Key:
                    GiveKeyReward(reward, player);
                    break;

                case BoxRewardSystem.RewardType.Weapon:
                    GiveWeaponReward(reward, player);
                    break;

                case BoxRewardSystem.RewardType.Pet:
                    GivePetReward(reward, player);
                    break;
            }
        }

        /// <summary>
        /// 열쇠 보상 지급
        /// </summary>
        private void GiveKeyReward(BoxReward reward, PlayerController player)
        {
            player.Stats.AddKeys(reward.keysDropped);
            
            // 열쇠 5개 모이면 상자 레벨 증가
            if (player.Stats.Keys >= 5)
            {
                player.Stats.UseKeys(5);
                player.Stats.IncreaseBoxLevel();
            }
        }

        /// <summary>
        /// 무기 보상 지급
        /// </summary>
        private void GiveWeaponReward(BoxReward reward, PlayerController player)
        {
            if (string.IsNullOrEmpty(reward.weaponType) || string.IsNullOrEmpty(reward.weaponGrade))
            {
                Debug.LogWarning("Weapon reward data incomplete");
                return;
            }

            // 인벤토리에 추가
            InventoryManager inventory = InventoryManager.Instance;
            if (inventory != null)
            {
                WeaponItem weaponItem = new WeaponItem
                {
                    weaponType = reward.weaponType,
                    weaponGrade = reward.weaponGrade
                };

                inventory.AddWeapon(weaponItem);

                // 최초 무기면 자동 장착
                WeaponController weaponController = player.GetComponent<WeaponController>();
                if (weaponController == null)
                {
                    weaponController = player.GetComponentInParent<WeaponController>();
                }

                if (weaponController != null && inventory.GetEquippedWeapon() == null)
                {
                    inventory.EquipWeapon(weaponItem);
                    weaponController.ChangeWeapon(reward.weaponType, reward.weaponGrade);
                }
            }
            else
            {
                // 인벤토리가 없으면 바로 장착
                WeaponController weaponController = player.GetComponent<WeaponController>();
                if (weaponController != null)
                {
                    weaponController.ChangeWeapon(reward.weaponType, reward.weaponGrade);
                }
            }

            Debug.Log($"Weapon added! Type: {reward.weaponType}, Grade: {reward.weaponGrade}");
        }

        /// <summary>
        /// 펫 보상 지급
        /// </summary>
        private void GivePetReward(BoxReward reward, PlayerController player)
        {
            if (string.IsNullOrEmpty(reward.petGrade))
            {
                Debug.LogWarning("Pet reward data incomplete");
                return;
            }

            // 펫 인벤토리에 추가 (5개 모이면 자동 합성)
            if (PetInventory.Instance != null)
            {
                PetInventory.Instance.AddPet(reward.petGrade);
                Debug.Log($"Pet added to inventory! Grade: {reward.petGrade}");
            }
            else
            {
                Debug.LogWarning("PetInventory not found");
            }
        }
    }
}

