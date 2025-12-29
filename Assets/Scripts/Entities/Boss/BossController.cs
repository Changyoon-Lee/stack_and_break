using UnityEngine;
using StackAndBreak.Combat;
using StackAndBreak.Data;
using StackAndBreak.Core;

namespace StackAndBreak.Entities.Boss
{
    /// <summary>
    /// 보스 컨트롤러 - 새로운 데미지 시스템 통합
    /// </summary>
    public class BossController : CombatEntity
    {
        [Header("Boss Settings")]
        [SerializeField] private BossPhase[] phases;
        [SerializeField] private int currentPhaseIndex = 0;
        [SerializeField] private string bossId;

        private BossPhase currentPhase;
        private TargetStats targetStats = new TargetStats();
        private Data.BossData bossData;

        public TargetStats GetTargetStats() => targetStats;
        public int CurrentPhaseIndex => currentPhaseIndex;
        public string BossId => bossId;

        protected override void Awake()
        {
            base.Awake();
            if (phases != null && phases.Length > 0)
            {
                currentPhase = phases[0];
            }
        }

        private void Start()
        {
            InitializeBoss();
        }

        private void Update()
        {
            if (targetStats.hp <= 0) return;

            CheckPhaseTransition();
            
            // 재생 처리
            if (DamageSystem.Instance != null)
            {
                DamageSystem.Instance.UpdateRegen(targetStats, Time.deltaTime);
            }
        }

        /// <summary>
        /// 보스 초기화
        /// </summary>
        public void InitializeBoss(string id = null, int phaseIndex = 0)
        {
            if (!string.IsNullOrEmpty(id))
            {
                bossId = id;
            }

            currentPhaseIndex = phaseIndex;
            
            // JSON 데이터에서 보스 데이터 로드
            if (DataManager.Instance != null && !string.IsNullOrEmpty(bossId))
            {
                bossData = DataManager.Instance.GetBossData(bossId);
            }

            if (bossData != null && bossData.phases != null && currentPhaseIndex < bossData.phases.Count)
            {
                var phase = bossData.phases[currentPhaseIndex];
                targetStats.InitializeFromBossData(phase.stats);
            }
        }

        /// <summary>
        /// Fire DOT 틱 처리
        /// </summary>
        public void ProcessFireDotTick(AttackerStats attacker)
        {
            if (DamageSystem.Instance != null && targetStats.hp > 0)
            {
                DamageSystem.Instance.ProcessFireDot(attacker, targetStats);
            }
        }

        /// <summary>
        /// Poison DOT 틱 처리
        /// </summary>
        public void ProcessPoisonDotTick(AttackerStats attacker)
        {
            if (DamageSystem.Instance != null && targetStats.hp > 0)
            {
                DamageSystem.Instance.ProcessPoisonDot(attacker, targetStats);
            }
        }

        protected override void OnDeath()
        {
            base.OnDeath();
            Core.GameManager.Instance?.OnBossDefeated();
        }

        private void CheckPhaseTransition()
        {
            if (bossData == null || bossData.phases == null) return;

            float hpPercentage = targetStats.hp / targetStats.maxHp;
            
            if (currentPhaseIndex < bossData.phases.Count - 1)
            {
                var nextPhase = bossData.phases[currentPhaseIndex + 1];
                // 페이즈 전환 조건 확인 (예: HP 퍼센트)
                if (hpPercentage <= 0.5f) // 예시
                {
                    TransitionToNextPhase();
                }
            }
        }

        private void TransitionToNextPhase()
        {
            currentPhaseIndex++;
            if (bossData != null && bossData.phases != null && currentPhaseIndex < bossData.phases.Count)
            {
                currentPhase = phases != null && currentPhaseIndex < phases.Length ? phases[currentPhaseIndex] : null;
                var phaseData = bossData.phases[currentPhaseIndex];
                targetStats.InitializeFromBossData(phaseData.stats);
                OnPhaseChanged(currentPhase);
            }
        }

        private void OnPhaseChanged(BossPhase phase)
        {
            Debug.Log($"Boss Phase Changed: {phase?.phaseName ?? "Unknown"}");
        }
    }
}
