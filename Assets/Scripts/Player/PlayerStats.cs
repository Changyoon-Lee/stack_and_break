using System;
using System.Collections.Generic;
using UnityEngine;
using StackAndBreak.Combat;
using StackAndBreak.Cards;
using StackAndBreak.Data;
using StackAndBreak.UI;

namespace StackAndBreak.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [Header("Level & Progress")]
        [SerializeField] private int level = 1;
        [SerializeField] private float experience = 0f;
        [SerializeField] private float experienceToNextLevel = 100f;
        [SerializeField] private int keys = 0;
        [SerializeField] private int boxLevel = 1;

        [Header("Base Stats")]
        [SerializeField] private float baseAttackPower = 10f;
        [SerializeField] private float baseDefense = 5f;
        [SerializeField] private float baseAttackSpeed = 1f;

        private float attackPowerModifier = 0f;
        private float defenseModifier = 0f;
        private float attackSpeedModifier = 0f;

        // 이벤트
        public event Action<int> OnLevelUp;
        public event Action<float> OnExperienceChanged;
        public event Action<int> OnKeysChanged;
        public event Action<int> OnBoxLevelChanged;

        // 프로퍼티
        public int Level => level;
        public float Experience => experience;
        public float ExperienceToNextLevel => experienceToNextLevel;
        public int Keys => keys;
        public int BoxLevel => boxLevel;

        public float GetAttackPower()
        {
            return baseAttackPower + attackPowerModifier;
        }

        public float GetDefense()
        {
            return baseDefense + defenseModifier;
        }

        public float GetAttackSpeed()
        {
            return Mathf.Max(0.1f, baseAttackSpeed + attackSpeedModifier);
        }

        /// <summary>
        /// 경험치 추가
        /// </summary>
        public void AddExperience(float amount)
        {
            experience += amount;
            OnExperienceChanged?.Invoke(experience);

            while (experience >= experienceToNextLevel)
            {
                experience -= experienceToNextLevel;
                LevelUp();
            }
        }

        /// <summary>
        /// 레벨 업
        /// </summary>
        private void LevelUp()
        {
            level++;
            experienceToNextLevel = CalculateExperienceForLevel(level);
            OnLevelUp?.Invoke(level);

            // 레벨업 시 스탯 증가
            baseAttackPower += 2f;
            baseDefense += 1f;

            // 카드 선택 트리거
            TriggerCardSelection();
        }

        /// <summary>
        /// 카드 선택 트리거
        /// </summary>
        private void TriggerCardSelection()
        {
            if (CardSelectionSystem.Instance != null)
            {
                List<CardData> choices = CardSelectionSystem.Instance.RollCardChoices();
                
                if (choices != null && choices.Count > 0)
                {
                    CardSelectionUI cardUI = FindObjectOfType<CardSelectionUI>();
                    if (cardUI != null)
                    {
                        cardUI.ShowCardChoices(choices);
                    }
                }
            }
        }

        /// <summary>
        /// 레벨에 따른 필요 경험치 계산
        /// </summary>
        private float CalculateExperienceForLevel(int targetLevel)
        {
            // 기본 공식: 100 * (1.2 ^ (level - 1))
            return 100f * Mathf.Pow(1.2f, targetLevel - 1);
        }

        /// <summary>
        /// 키 추가
        /// </summary>
        public void AddKeys(int amount)
        {
            keys += amount;
            OnKeysChanged?.Invoke(keys);
        }

        /// <summary>
        /// 키 사용
        /// </summary>
        public bool UseKey()
        {
            if (keys > 0)
            {
                keys--;
                OnKeysChanged?.Invoke(keys);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 키 여러 개 사용
        /// </summary>
        public bool UseKeys(int amount)
        {
            if (keys >= amount)
            {
                keys -= amount;
                OnKeysChanged?.Invoke(keys);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 상자 레벨 설정
        /// </summary>
        public void SetBoxLevel(int newLevel)
        {
            boxLevel = Mathf.Max(1, newLevel);
            OnBoxLevelChanged?.Invoke(boxLevel);
        }

        /// <summary>
        /// 상자 레벨 증가
        /// </summary>
        public void IncreaseBoxLevel()
        {
            SetBoxLevel(boxLevel + 1);
        }

        /// <summary>
        /// 스탯 업데이트 (서버에서 받은 데이터로)
        /// </summary>
        public void UpdateStats(float attackPower, float defense, float attackSpeed)
        {
            baseAttackPower = attackPower;
            baseDefense = defense;
            baseAttackSpeed = attackSpeed;
        }

        public void AddModifier(float attackMod, float defenseMod, float speedMod)
        {
            attackPowerModifier += attackMod;
            defenseModifier += defenseMod;
            attackSpeedModifier += speedMod;
        }

        public void RemoveModifier(float attackMod, float defenseMod, float speedMod)
        {
            attackPowerModifier -= attackMod;
            defenseModifier -= defenseMod;
            attackSpeedModifier -= speedMod;
        }
    }
}

