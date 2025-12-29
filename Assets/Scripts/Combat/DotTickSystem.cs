using System.Collections.Generic;
using UnityEngine;
using StackAndBreak.Entities.Box;
using StackAndBreak.Entities.Boss;
using StackAndBreak.Weapons;
using StackAndBreak.Player;

namespace StackAndBreak.Combat
{
    /// <summary>
    /// DOT 틱 시스템 - Fire (0.5초), Poison (1초) 처리
    /// </summary>
    public class DotTickSystem : MonoBehaviour
    {
        public static DotTickSystem Instance { get; private set; }

        [Header("DOT Settings")]
        [SerializeField] private float fireTickInterval = 0.5f;
        [SerializeField] private float poisonTickInterval = 1f;

        private float fireTimer = 0f;
        private float poisonTimer = 0f;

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

        private void Update()
        {
            fireTimer += Time.deltaTime;
            poisonTimer += Time.deltaTime;

            // Fire DOT 처리 (0.5초)
            if (fireTimer >= fireTickInterval)
            {
                ProcessAllFireDots();
                fireTimer = 0f;
            }

            // Poison DOT 처리 (1초)
            if (poisonTimer >= poisonTickInterval)
            {
                ProcessAllPoisonDots();
                poisonTimer = 0f;
            }
        }

        /// <summary>
        /// 모든 Fire DOT 처리
        /// </summary>
        private void ProcessAllFireDots()
        {
            // 플레이어의 AttackerStats 가져오기
            PlayerController[] players = FindObjectsOfType<PlayerController>();
            foreach (var player in players)
            {
                if (!player.IsLocalPlayer) continue;

                WeaponController weapon = player.GetComponent<WeaponController>();
                if (weapon == null || weapon.AttackerStats == null) continue;

                AttackerStats attacker = weapon.AttackerStats;

                // 모든 상자에 Fire DOT 적용
                BoxController[] boxes = FindObjectsOfType<BoxController>();
                foreach (var box in boxes)
                {
                    if (!box.IsBroken && box.Stats.fireStacks > 0)
                    {
                        box.ProcessFireDotTick(attacker);
                    }
                }

                // 보스에 Fire DOT 적용
                BossController[] bosses = FindObjectsOfType<BossController>();
                foreach (var boss in bosses)
                {
                    if (boss.GetTargetStats().hp > 0 && boss.GetTargetStats().fireStacks > 0)
                    {
                        boss.ProcessFireDotTick(attacker);
                    }
                }
            }
        }

        /// <summary>
        /// 모든 Poison DOT 처리
        /// </summary>
        private void ProcessAllPoisonDots()
        {
            // 플레이어의 AttackerStats 가져오기
            PlayerController[] players = FindObjectsOfType<PlayerController>();
            foreach (var player in players)
            {
                if (!player.IsLocalPlayer) continue;

                WeaponController weapon = player.GetComponent<WeaponController>();
                if (weapon == null || weapon.AttackerStats == null) continue;

                AttackerStats attacker = weapon.AttackerStats;

                // 모든 상자에 Poison DOT 적용
                BoxController[] boxes = FindObjectsOfType<BoxController>();
                foreach (var box in boxes)
                {
                    if (!box.IsBroken && box.Stats.poisonStacks > 0)
                    {
                        box.ProcessPoisonDotTick(attacker);
                    }
                }

                // 보스에 Poison DOT 적용
                BossController[] bosses = FindObjectsOfType<BossController>();
                foreach (var boss in bosses)
                {
                    if (boss.GetTargetStats().hp > 0 && boss.GetTargetStats().poisonStacks > 0)
                    {
                        boss.ProcessPoisonDotTick(attacker);
                    }
                }
            }
        }
    }
}

