using System;
using System.Collections;
using UnityEngine;
using StackAndBreak.Data;

namespace StackAndBreak.Data
{
    /// <summary>
    /// 모든 게임 데이터를 중앙에서 관리하는 싱글톤 매니저
    /// </summary>
    public class DataManager : MonoBehaviour
    {
        public static DataManager Instance { get; private set; }

        [Header("Data Files")]
        [SerializeField] private string bossDataPath = "data/boss.json";
        [SerializeField] private string boxDataPath = "data/box.json";
        [SerializeField] private string weaponDataPath = "data/weapon.json";
        [SerializeField] private string cardDataPath = "data/card.json";
        [SerializeField] private string petDataPath = "data/pet.json";

        // 로드된 데이터
        private BossDataRoot bossData;
        private BoxDataRoot boxData;
        private WeaponDataRoot weaponData;
        private CardDataRoot cardData;
        private PetDataRoot petData;

        // 로드 상태
        private bool isDataLoaded = false;
        public bool IsDataLoaded => isDataLoaded;

        // 이벤트
        public event Action OnDataLoaded;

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

        private void Start()
        {
            StartCoroutine(LoadAllData());
        }

        /// <summary>
        /// 모든 데이터를 비동기로 로드
        /// </summary>
        private IEnumerator LoadAllData()
        {
            Debug.Log("Loading game data...");

            // 보스 데이터 로드
            LoadBossData();
            yield return null;

            // 박스 데이터 로드
            LoadBoxData();
            yield return null;

            // 무기 데이터 로드
            LoadWeaponData();
            yield return null;

            // 카드 데이터 로드
            LoadCardData();
            yield return null;

            // 펫 데이터 로드
            LoadPetData();
            yield return null;

            isDataLoaded = true;
            Debug.Log("All game data loaded successfully!");
            OnDataLoaded?.Invoke();
        }

        private void LoadBossData()
        {
            try
            {
                bossData = DataLoader.LoadJson<BossDataRoot>(bossDataPath);
                if (bossData == null || bossData.bosses == null || bossData.bosses.Count == 0)
                {
                    Debug.LogError("Failed to load boss data or data is empty");
                }
                else
                {
                    Debug.Log($"Loaded {bossData.bosses.Count} bosses");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error loading boss data: {e.Message}");
            }
        }

        private void LoadBoxData()
        {
            try
            {
                boxData = DataLoader.LoadJson<BoxDataRoot>(boxDataPath);
                if (boxData == null || boxData.box_levels == null || boxData.box_levels.Count == 0)
                {
                    Debug.LogError("Failed to load box data or data is empty");
                }
                else
                {
                    Debug.Log($"Loaded {boxData.box_levels.Count} box levels");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error loading box data: {e.Message}");
            }
        }

        private void LoadWeaponData()
        {
            try
            {
                // Unity JsonUtility는 Dictionary를 직접 지원하지 않으므로
                // 문자열로 로드 후 수동 파싱이 필요할 수 있음
                string jsonString = DataLoader.LoadJsonString(weaponDataPath);
                if (string.IsNullOrEmpty(jsonString))
                {
                    Debug.LogError("Failed to load weapon data");
                    return;
                }

                // 간단한 파싱 (필요시 개선)
                weaponData = DataLoader.FromJson<WeaponDataRoot>(jsonString);
                if (weaponData == null)
                {
                    Debug.LogError("Failed to parse weapon data");
                }
                else
                {
                    Debug.Log("Weapon data loaded");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error loading weapon data: {e.Message}");
            }
        }

        private void LoadCardData()
        {
            try
            {
                cardData = DataLoader.LoadJson<CardDataRoot>(cardDataPath);
                if (cardData == null || cardData.cards == null || cardData.cards.Count == 0)
                {
                    Debug.LogError("Failed to load card data or data is empty");
                }
                else
                {
                    Debug.Log($"Loaded {cardData.cards.Count} cards");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error loading card data: {e.Message}");
            }
        }

        private void LoadPetData()
        {
            try
            {
                petData = DataLoader.LoadJson<PetDataRoot>(petDataPath);
                if (petData == null || petData.pets == null || petData.pets.Count == 0)
                {
                    Debug.LogError("Failed to load pet data or data is empty");
                }
                else
                {
                    Debug.Log($"Loaded {petData.pets.Count} pets");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error loading pet data: {e.Message}");
            }
        }

        // 데이터 접근 메서드들
        public BossData GetBossData(string bossId)
        {
            if (bossData?.bosses == null) return null;
            return bossData.bosses.Find(b => b.id == bossId);
        }

        public BossData GetBossDataByIndex(int index)
        {
            if (bossData?.bosses == null || index < 0 || index >= bossData.bosses.Count)
                return null;
            return bossData.bosses[index];
        }

        public BoxLevelData GetBoxLevelData(int level)
        {
            if (boxData?.box_levels == null) return null;
            return boxData.box_levels.Find(b => b.level == level);
        }

        public CardData GetCardData(string cardId)
        {
            if (cardData?.cards == null) return null;
            return cardData.cards.Find(c => c.card_id == cardId);
        }

        public PetData GetPetData(string petId)
        {
            if (petData?.pets == null) return null;
            return petData.pets.Find(p => p.pet_id == petId);
        }

        // 전체 데이터 접근
        public BossDataRoot GetAllBossData() => bossData;
        public BoxDataRoot GetAllBoxData() => boxData;
        public WeaponDataRoot GetAllWeaponData() => weaponData;
        public CardDataRoot GetAllCardData() => cardData;
        public PetDataRoot GetAllPetData() => petData;
    }
}

