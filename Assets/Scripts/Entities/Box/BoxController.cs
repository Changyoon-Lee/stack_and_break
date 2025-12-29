using System;
using UnityEngine;
using StackAndBreak.Combat;
using StackAndBreak.Data;
using StackAndBreak.Player;
using StackAndBreak.Weapons;
using StackAndBreak.Rewards;

namespace StackAndBreak.Entities.Box
{
    /// <summary>
    /// 상자 컨트롤러 - 새로운 데미지 시스템 통합
    /// </summary>
    public class BoxController : MonoBehaviour
    {
        [Header("Box Settings")]
        [SerializeField] private int boxLevel = 1;
        [SerializeField] private string boxId;
        [SerializeField] private Vector2 spawnPosition;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private GameObject breakEffect;

        private Data.BoxLevelData boxData;
        private TargetStats targetStats = new TargetStats();
        private bool isBroken = false;

        // 이벤트
        public event Action<BoxController, BoxReward> OnBoxBroken;
        public event Action<BoxController> OnBoxRespawned;

        public int BoxLevel => boxLevel;
        public float CurrentHP => targetStats.hp;
        public float MaxHP => targetStats.maxHp;
        public float CurrentShield => targetStats.shield;
        public float MaxShield => targetStats.maxShield;
        public bool IsBroken => isBroken;
        public string BoxId => boxId;
        public TargetStats Stats => targetStats;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
        }

        private void Start()
        {
            InitializeBox();
        }

        private void Update()
        {
            if (isBroken) return;

            // DOT 처리
            ProcessDots(Time.deltaTime);

            // 재생 처리
            if (DamageSystem.Instance != null)
            {
                DamageSystem.Instance.UpdateRegen(targetStats, Time.deltaTime);
            }
        }

        /// <summary>
        /// 상자 초기화
        /// </summary>
        public void InitializeBox(int level = 1, string id = null)
        {
            boxLevel = level;
            if (!string.IsNullOrEmpty(id))
            {
                boxId = id;
            }
            else if (string.IsNullOrEmpty(boxId))
            {
                boxId = Guid.NewGuid().ToString();
            }

            // JSON 데이터에서 레벨 데이터 로드
            if (DataManager.Instance != null)
            {
                boxData = DataManager.Instance.GetBoxLevelData(boxLevel);
            }

            if (boxData == null)
            {
                Debug.LogError($"Box level data not found for level {boxLevel}");
                return;
            }

            // TargetStats 초기화
            targetStats.InitializeFromData(boxData);
            isBroken = false;
            spawnPosition = transform.position;
        }

        /// <summary>
        /// 상자에 데미지 적용 (새로운 데미지 시스템 사용)
        /// </summary>
        public void TakeBreakDamage(AttackerStats attacker, PlayerController playerController = null)
        {
            if (isBroken || DamageSystem.Instance == null) return;

            // 물리 공격 적용
            DamageSystem.Instance.ApplyPhysicalHit(attacker, targetStats, isBoss: false);

            // 체력이 0이 되면 파괴
            if (targetStats.hp <= 0f)
            {
                BreakBox(playerController);
            }
        }

        /// <summary>
        /// DOT 처리
        /// </summary>
        private void ProcessDots(float deltaTime)
        {
            if (DamageSystem.Instance == null) return;

            // Fire DOT (0.5초 틱)
            if (targetStats.fireStacks > 0)
            {
                // Fire DOT는 별도 타이머로 처리 (DotHandler에서)
                // 여기서는 스택만 관리
            }

            // Poison DOT (1초 틱)
            if (targetStats.poisonStacks > 0)
            {
                // Poison DOT는 별도 타이머로 처리
            }
        }

        /// <summary>
        /// Fire DOT 틱 처리 (0.5초마다 호출)
        /// </summary>
        public void ProcessFireDotTick(AttackerStats attacker)
        {
            if (DamageSystem.Instance != null && !isBroken)
            {
                DamageSystem.Instance.ProcessFireDot(attacker, targetStats);

                if (targetStats.hp <= 0f)
                {
                    BreakBox(null);
                }
            }
        }

        /// <summary>
        /// Poison DOT 틱 처리 (1초마다 호출)
        /// </summary>
        public void ProcessPoisonDotTick(AttackerStats attacker)
        {
            if (DamageSystem.Instance != null && !isBroken)
            {
                DamageSystem.Instance.ProcessPoisonDot(attacker, targetStats);

                if (targetStats.hp <= 0f)
                {
                    BreakBox(null);
                }
            }
        }

        /// <summary>
        /// 상자 파괴
        /// </summary>
        private void BreakBox(PlayerController attacker)
        {
            if (isBroken) return;

            isBroken = true;

            // 보상 계산
            BoxReward reward = CalculateReward(attacker);

            // 보상 드롭 생성 (상자 주변에 떨어뜨리기)
            if (RewardManager.Instance != null && reward.rewardType != BoxRewardSystem.RewardType.None)
            {
                Vector2 dropPosition = (Vector2)transform.position + UnityEngine.Random.insideUnitCircle * 1.5f;
                RewardManager.Instance.DropReward(reward, dropPosition, attacker);
            }
            else
            {
                // 경험치는 바로 지급
                if (attacker != null && attacker.Stats != null)
                {
                    attacker.Stats.AddExperience(reward.expReward);
                }
            }

            // 파괴 이펙트
            if (breakEffect != null)
            {
                Instantiate(breakEffect, transform.position, Quaternion.identity);
            }

            // 이벤트 발생
            OnBoxBroken?.Invoke(this, reward);

            // 즉시 리스폰
            RespawnBox();
        }

        /// <summary>
        /// 보상 계산 (무기/펫/열쇠 중 하나만)
        /// </summary>
        private BoxReward CalculateReward(PlayerController attacker)
        {
            // BoxRewardSystem을 사용하여 보상 계산
            if (boxData != null)
            {
                return BoxRewardSystem.CalculateReward(boxData);
            }
            return new BoxReward { expReward = 0, rewardType = BoxRewardSystem.RewardType.None };
        }


        /// <summary>
        /// 상자 리스폰
        /// </summary>
        private void RespawnBox()
        {
            // 레벨 증가 (최대 레벨까지)
            if (boxData != null)
            {
                int maxLevel = 10; // JSON 데이터에서 가져올 수 있음
                if (boxLevel < maxLevel)
                {
                    boxLevel++;
                }
            }

            // 초기화
            InitializeBox(boxLevel, boxId);

            // 위치 리셋
            transform.position = spawnPosition;

            // 이벤트 발생
            OnBoxRespawned?.Invoke(this);
        }
    }

}
