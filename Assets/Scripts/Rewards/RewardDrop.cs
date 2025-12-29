using UnityEngine;
using StackAndBreak.Entities.Box;
using StackAndBreak.Player;

namespace StackAndBreak.Rewards
{
    /// <summary>
    /// 보상 드롭 - 상자 주변에 보상 떨어뜨리기
    /// </summary>
    public class RewardDrop : MonoBehaviour
    {
        [Header("Drop Settings")]
        [SerializeField] private float dropRadius = 1.5f;
        [SerializeField] private float dropForce = 2f;
        [SerializeField] private float lifetime = 10f;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite keySprite;
        [SerializeField] private Sprite weaponSprite;
        [SerializeField] private Sprite petSprite;

        private BoxReward reward;
        private PlayerController targetPlayer;
        private Rigidbody2D rb;
        private bool isCollecting = false;
        private float collectSpeed = 5f;

        public BoxReward Reward => reward;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0.5f;
                rb.drag = 2f;
            }
        }

        private void Start()
        {
            // 일정 시간 후 자동 파괴
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            // 수집 중이면 플레이어에게 이동
            if (isCollecting && targetPlayer != null)
            {
                Vector2 direction = (targetPlayer.transform.position - transform.position).normalized;
                transform.position += (Vector3)(direction * collectSpeed * Time.deltaTime);

                // 거리가 가까우면 수집
                if (Vector2.Distance(transform.position, targetPlayer.transform.position) < 0.3f)
                {
                    CollectReward();
                }
            }
        }

        /// <summary>
        /// 보상 드롭 초기화
        /// </summary>
        public void Initialize(BoxReward rewardData, Vector2 spawnPosition, PlayerController player)
        {
            reward = rewardData;
            targetPlayer = player;

            transform.position = spawnPosition;

            // 랜덤 방향으로 튕기기
            Vector2 randomDirection = Random.insideUnitCircle.normalized;
            if (rb != null)
            {
                rb.AddForce(randomDirection * dropForce, ForceMode2D.Impulse);
            }

            // 스프라이트 설정
            SetSprite(rewardData);

            // 열쇠는 자동 수집 시작 (UI로 이동)
            if (rewardData.rewardType == BoxRewardSystem.RewardType.Key)
            {
                StartKeyCollection();
            }
        }

        /// <summary>
        /// 스프라이트 설정
        /// </summary>
        private void SetSprite(BoxReward rewardData)
        {
            if (spriteRenderer == null) return;

            switch (rewardData.rewardType)
            {
                case BoxRewardSystem.RewardType.Key:
                    if (keySprite != null) spriteRenderer.sprite = keySprite;
                    break;
                case BoxRewardSystem.RewardType.Weapon:
                    if (weaponSprite != null) spriteRenderer.sprite = weaponSprite;
                    break;
                case BoxRewardSystem.RewardType.Pet:
                    if (petSprite != null) spriteRenderer.sprite = petSprite;
                    break;
            }
        }

        /// <summary>
        /// 열쇠 수집 시작 (UI로 이동)
        /// </summary>
        private void StartKeyCollection()
        {
            isCollecting = true;
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.gravityScale = 0f;
            }

            // KeyUI로 이동하는 애니메이션
            UI.KeyUI keyUI = FindObjectOfType<UI.KeyUI>();
            if (keyUI != null)
            {
                keyUI.PlayKeyCollectAnimation(transform.position);
            }

            // 바로 수집 처리
            CollectReward();
        }

        /// <summary>
        /// 수집 시작 (일반)
        /// </summary>
        public void StartCollecting()
        {
            isCollecting = true;
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.gravityScale = 0f;
            }
        }

        /// <summary>
        /// 보상 수집
        /// </summary>
        private void CollectReward()
        {
            if (reward == null || targetPlayer == null) return;

            // 보상 지급
            RewardManager.Instance?.GiveReward(reward, targetPlayer);

            // 파괴
            Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // 플레이어와 충돌 시 수집
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null && player.IsLocalPlayer)
            {
                StartCollecting();
            }
        }
    }
}

