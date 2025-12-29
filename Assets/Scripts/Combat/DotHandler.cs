using UnityEngine;
using StackAndBreak.Core;

namespace StackAndBreak.Combat
{
    /// <summary>
    /// DOT (Damage Over Time) 처리 시스템
    /// Fire DOT (0.5초), Poison DOT (1초)
    /// </summary>
    public class DotHandler : MonoBehaviour
    {
        public static DotHandler Instance { get; private set; }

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

            // 재생 처리
            ProcessAllRegen(Time.deltaTime);
        }

        /// <summary>
        /// 모든 Fire DOT 처리
        /// </summary>
        private void ProcessAllFireDots()
        {
            // BoxController와 BossController에서 처리
            // 각 엔티티가 자신의 DOT를 처리하도록 함
        }

        /// <summary>
        /// 모든 Poison DOT 처리
        /// </summary>
        private void ProcessAllPoisonDots()
        {
            // BoxController와 BossController에서 처리
        }

        /// <summary>
        /// 모든 재생 처리
        /// </summary>
        private void ProcessAllRegen(float deltaTime)
        {
            // BoxController와 BossController에서 처리
        }
    }
}

