using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using StackAndBreak.Data;

namespace StackAndBreak.Pets
{
    /// <summary>
    /// 펫 인벤토리 - 펫 보유 및 합성 시스템
    /// </summary>
    public class PetInventory : MonoBehaviour
    {
        public static PetInventory Instance { get; private set; }

        // 등급별 펫 개수
        private Dictionary<string, int> petCountByGrade = new Dictionary<string, int>();

        // 이벤트
        public event Action<string, int> OnPetCountChanged;
        public event Action<string> OnPetMerged;
        public event Action<string> OnPetAutoSpawn; // 합성 시 자동 스폰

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

            // 등급 초기화
            InitializeGrades();
        }

        private void InitializeGrades()
        {
            string[] grades = { "일반", "고급", "희귀", "영웅", "전설" };
            foreach (var grade in grades)
            {
                petCountByGrade[grade] = 0;
            }
        }

        /// <summary>
        /// 펫 추가
        /// </summary>
        public void AddPet(string grade)
        {
            if (!petCountByGrade.ContainsKey(grade))
            {
                petCountByGrade[grade] = 0;
            }

            petCountByGrade[grade]++;
            OnPetCountChanged?.Invoke(grade, petCountByGrade[grade]);

            // 5개 모이면 자동 합성
            CheckAndMerge(grade);
        }

        /// <summary>
        /// 펫 합성 체크 및 실행
        /// </summary>
        private void CheckAndMerge(string grade)
        {
            if (!petCountByGrade.ContainsKey(grade) || petCountByGrade[grade] < 5)
            {
                return;
            }

            // 다음 등급 가져오기
            string nextGrade = GetNextGrade(grade);
            if (string.IsNullOrEmpty(nextGrade))
            {
                // 최고 등급이면 합성 불가
                return;
            }

            // 5개 제거
            petCountByGrade[grade] -= 5;
            OnPetCountChanged?.Invoke(grade, petCountByGrade[grade]);

            // 다음 등급 펫 1개 추가
            AddPet(nextGrade);
            OnPetMerged?.Invoke(nextGrade);

            // 합성된 펫 자동 스폰 (선택사항)
            // OnPetAutoSpawn?.Invoke(nextGrade);

            // 재귀적으로 다시 체크 (합성된 펫이 또 5개가 될 수 있음)
            CheckAndMerge(nextGrade);
        }

        /// <summary>
        /// 다음 등급 가져오기
        /// </summary>
        private string GetNextGrade(string currentGrade)
        {
            string[] grades = { "일반", "고급", "희귀", "영웅", "전설" };
            int currentIndex = Array.IndexOf(grades, currentGrade);

            if (currentIndex < 0 || currentIndex >= grades.Length - 1)
            {
                return null; // 최고 등급
            }

            return grades[currentIndex + 1];
        }

        /// <summary>
        /// 펫 개수 가져오기
        /// </summary>
        public int GetPetCount(string grade)
        {
            return petCountByGrade.ContainsKey(grade) ? petCountByGrade[grade] : 0;
        }

        /// <summary>
        /// 모든 펫 정보 가져오기
        /// </summary>
        public Dictionary<string, int> GetAllPets()
        {
            return new Dictionary<string, int>(petCountByGrade);
        }

        /// <summary>
        /// 펫 사용 (스폰)
        /// </summary>
        public bool UsePet(string grade, int count = 1)
        {
            if (!petCountByGrade.ContainsKey(grade) || petCountByGrade[grade] < count)
            {
                return false;
            }

            petCountByGrade[grade] -= count;
            OnPetCountChanged?.Invoke(grade, petCountByGrade[grade]);
            return true;
        }
    }
}

