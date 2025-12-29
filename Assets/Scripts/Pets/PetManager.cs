using System.Collections.Generic;
using UnityEngine;
using StackAndBreak.Player;
using StackAndBreak.Data;
using StackAndBreak.Entities.Box;

namespace StackAndBreak.Pets
{
    /// <summary>
    /// 펫 관리 시스템
    /// </summary>
    public class PetManager : MonoBehaviour
    {
        public static PetManager Instance { get; private set; }

        [Header("Pet Settings")]
        [SerializeField] private GameObject petPrefab;
        [SerializeField] private float followDistance = 2f;
        [SerializeField] private float attackRange = 3f;

        private List<PetController> activePets = new List<PetController>();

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
        /// 펫 스폰
        /// </summary>
        public void SpawnPet(string petId, PlayerController owner)
        {
            if (petPrefab == null || owner == null)
            {
                Debug.LogError("Pet prefab or owner not assigned");
                return;
            }

            // 펫 데이터 가져오기
            PetData petData = DataManager.Instance?.GetPetData(petId);
            if (petData == null)
            {
                Debug.LogError($"Pet data not found: {petId}");
                return;
            }

            // 펫 생성
            GameObject petObj = Instantiate(petPrefab, owner.transform.position, Quaternion.identity);
            PetController pet = petObj.GetComponent<PetController>();

            if (pet != null)
            {
                pet.Initialize(petData, owner, followDistance, attackRange);
                activePets.Add(pet);
            }
        }

        /// <summary>
        /// 모든 펫 제거
        /// </summary>
        public void ClearAllPets()
        {
            foreach (var pet in activePets)
            {
                if (pet != null)
                {
                    Destroy(pet.gameObject);
                }
            }
            activePets.Clear();
        }
    }
}

