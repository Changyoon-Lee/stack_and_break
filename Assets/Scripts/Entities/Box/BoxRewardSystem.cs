using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using StackAndBreak.Data;

namespace StackAndBreak.Entities.Box
{
    /// <summary>
    /// 상자 보상 시스템 - 무기/펫/열쇠 중 하나만 드롭, 상자 레벨별 등급 확률
    /// </summary>
    public static class BoxRewardSystem
    {
        /// <summary>
        /// 보상 타입
        /// </summary>
        public enum RewardType
        {
            None,      // 아무것도 안 떨어짐
            Key,       // 열쇠
            Weapon,    // 무기
            Pet        // 펫
        }

        // 무기 등급별 가중치 (상자 레벨에 따라 조정)
        private static readonly Dictionary<int, float[]> WeaponGradeWeights = new Dictionary<int, float[]>
        {
            { 1, new float[] { 1.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f } }, // 일반만
            { 2, new float[] { 0.7f, 0.3f, 0.0f, 0.0f, 0.0f, 0.0f } },
            { 3, new float[] { 0.5f, 0.4f, 0.1f, 0.0f, 0.0f, 0.0f } },
            { 4, new float[] { 0.3f, 0.4f, 0.2f, 0.1f, 0.0f, 0.0f } },
            { 5, new float[] { 0.2f, 0.3f, 0.3f, 0.15f, 0.05f, 0.0f } },
            { 6, new float[] { 0.1f, 0.2f, 0.3f, 0.25f, 0.1f, 0.05f } },
            { 7, new float[] { 0.05f, 0.15f, 0.25f, 0.3f, 0.15f, 0.1f } },
            { 8, new float[] { 0.0f, 0.1f, 0.2f, 0.3f, 0.25f, 0.15f } },
            { 9, new float[] { 0.0f, 0.05f, 0.15f, 0.25f, 0.3f, 0.25f } },
            { 10, new float[] { 0.0f, 0.0f, 0.1f, 0.2f, 0.3f, 0.4f } } // 전설, 신 위주
        };

        // 펫 등급별 가중치 (상자 레벨에 따라 조정)
        private static readonly Dictionary<int, float[]> PetGradeWeights = new Dictionary<int, float[]>
        {
            { 1, new float[] { 1.0f, 0.0f, 0.0f, 0.0f, 0.0f } }, // 일반만
            { 2, new float[] { 0.7f, 0.3f, 0.0f, 0.0f, 0.0f } },
            { 3, new float[] { 0.5f, 0.4f, 0.1f, 0.0f, 0.0f } },
            { 4, new float[] { 0.3f, 0.4f, 0.2f, 0.1f, 0.0f } },
            { 5, new float[] { 0.2f, 0.3f, 0.3f, 0.15f, 0.05f } },
            { 6, new float[] { 0.1f, 0.2f, 0.3f, 0.25f, 0.1f } },
            { 7, new float[] { 0.05f, 0.15f, 0.25f, 0.3f, 0.25f } },
            { 8, new float[] { 0.0f, 0.1f, 0.2f, 0.3f, 0.4f } },
            { 9, new float[] { 0.0f, 0.05f, 0.15f, 0.25f, 0.55f } },
            { 10, new float[] { 0.0f, 0.0f, 0.1f, 0.2f, 0.7f } } // 전설 위주
        };

        private static readonly string[] WeaponGrades = { "일반", "고급", "희귀", "영웅", "전설", "신" };
        private static readonly string[] PetGrades = { "일반", "고급", "희귀", "영웅", "전설" };

        /// <summary>
        /// 보상 계산 (무기/펫/열쇠 중 하나만)
        /// </summary>
        public static BoxReward CalculateReward(Data.BoxLevelData boxData)
        {
            BoxReward reward = new BoxReward
            {
                expReward = boxData.expReward, // 경험치는 확정
                rewardType = RewardType.None
            };

            // 가중치 기반으로 하나만 선택
            float random = UnityEngine.Random.value;
            float totalChance = boxData.keyDropChance + boxData.weaponDropChance + boxData.petDropChance;

            if (totalChance <= 0f)
            {
                return reward; // 드롭 없음
            }

            // 정규화된 확률
            float normalizedKeyChance = boxData.keyDropChance / totalChance;
            float normalizedWeaponChance = boxData.weaponDropChance / totalChance;
            float normalizedPetChance = boxData.petDropChance / totalChance;

            // 가중치 기반 선택
            if (random < normalizedKeyChance)
            {
                reward.rewardType = RewardType.Key;
                reward.keysDropped = 1;
            }
            else if (random < normalizedKeyChance + normalizedWeaponChance)
            {
                reward.rewardType = RewardType.Weapon;
                reward.weaponDropped = true;
                reward.weaponType = GetRandomWeaponType();
                reward.weaponGrade = GetWeaponGradeByLevel(boxData.level);
            }
            else
            {
                reward.rewardType = RewardType.Pet;
                reward.petDropped = true;
                reward.petGrade = GetPetGradeByLevel(boxData.level);
            }

            return reward;
        }

        /// <summary>
        /// 랜덤 무기 타입 선택
        /// </summary>
        private static string GetRandomWeaponType()
        {
            string[] types = { "검", "단검", "지팡이", "둔기", "활" };
            return types[UnityEngine.Random.Range(0, types.Length)];
        }

        /// <summary>
        /// 상자 레벨 기반 무기 등급 결정 (가중치 기반)
        /// </summary>
        private static string GetWeaponGradeByLevel(int boxLevel)
        {
            int level = Mathf.Clamp(boxLevel, 1, 10);
            
            if (!WeaponGradeWeights.ContainsKey(level))
            {
                level = 1; // 기본값
            }

            float[] weights = WeaponGradeWeights[level];
            float random = UnityEngine.Random.value;
            float totalWeight = weights.Sum();

            float cumulative = 0f;
            for (int i = 0; i < weights.Length; i++)
            {
                cumulative += weights[i] / totalWeight;
                if (random <= cumulative)
                {
                    return WeaponGrades[i];
                }
            }

            return WeaponGrades[WeaponGrades.Length - 1]; // 마지막 등급
        }

        /// <summary>
        /// 상자 레벨 기반 펫 등급 결정 (가중치 기반)
        /// </summary>
        private static string GetPetGradeByLevel(int boxLevel)
        {
            int level = Mathf.Clamp(boxLevel, 1, 10);
            
            if (!PetGradeWeights.ContainsKey(level))
            {
                level = 1; // 기본값
            }

            float[] weights = PetGradeWeights[level];
            float random = UnityEngine.Random.value;
            float totalWeight = weights.Sum();

            float cumulative = 0f;
            for (int i = 0; i < weights.Length; i++)
            {
                cumulative += weights[i] / totalWeight;
                if (random <= cumulative)
                {
                    return PetGrades[i];
                }
            }

            return PetGrades[PetGrades.Length - 1]; // 마지막 등급
        }

        /// <summary>
        /// 등급에 맞는 펫 ID 선택
        /// </summary>
        public static string GetPetIdByGrade(string grade)
        {
            if (DataManager.Instance == null) return null;

            PetDataRoot petData = DataManager.Instance.GetAllPetData();
            if (petData == null || petData.pets == null || petData.pets.Count == 0)
            {
                return null;
            }

            // 해당 등급의 펫만 필터링
            List<PetData> gradePets = petData.pets.Where(p => p.grade == grade).ToList();
            
            if (gradePets.Count == 0)
            {
                // 등급에 맞는 펫이 없으면 랜덤
                int randomIndex = UnityEngine.Random.Range(0, petData.pets.Count);
                return petData.pets[randomIndex].pet_id;
            }

            int index = UnityEngine.Random.Range(0, gradePets.Count);
            return gradePets[index].pet_id;
        }
    }

    /// <summary>
    /// 상자 보상 데이터
    /// </summary>
    [Serializable]
    public class BoxReward
    {
        // 확정 보상
        public float expReward;

        // 드롭 보상 (하나만)
        public BoxRewardSystem.RewardType rewardType;
        public int keysDropped;
        
        // 무기 정보 (무기 드롭 시)
        public bool weaponDropped;
        public string weaponType;
        public string weaponGrade;
        
        // 펫 정보 (펫 드롭 시)
        public bool petDropped;
        public string petGrade; // 펫은 등급만 있음
    }
}
