using UnityEngine;
using StackAndBreak.Combat;
using StackAndBreak.Network;
using StackAndBreak.Core;

namespace StackAndBreak.Player
{
    /// <summary>
    /// 플레이어 컨트롤러 - 구역 이동은 서버에서 관리, 자동 공격 시스템
    /// </summary>
    public class PlayerController : CombatEntity
    {
        [Header("Player Settings")]
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private AutoAttack autoAttack;
        [SerializeField] private string playerId;
        [SerializeField] private bool isLocalPlayer = false;

        private Rigidbody2D rb;
        private Vector2 serverPosition;
        private Vector2 targetPosition;
        private bool isPositionSyncing = false;
        private FarmingArea assignedArea;
        private BossArea bossArea;

        public string PlayerId => playerId;
        public bool IsLocalPlayer => isLocalPlayer;
        public PlayerStats Stats => playerStats;

        protected override void Awake()
        {
            base.Awake();
            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                rb.drag = 5f;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }

            if (playerStats == null)
            {
                playerStats = GetComponent<PlayerStats>();
            }
            if (autoAttack == null)
            {
                autoAttack = GetComponent<AutoAttack>();
            }
        }

        private void Start()
        {
            // NetworkManager 이벤트 구독은 필요시 추가
        }

        private void OnDestroy()
        {
            // NetworkManager 이벤트 구독 해제는 필요시 추가
        }

        private void Update()
        {
            // 서버에서 받은 위치로 이동 (구역 이동은 서버에서 관리)
            if (isPositionSyncing)
            {
                transform.position = Vector2.Lerp(transform.position, targetPosition, Time.deltaTime * 5f);
                if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
                {
                    transform.position = targetPosition;
                    isPositionSyncing = false;
                }
            }

            // 지역 제한 체크 (로컬 플레이어만)
            if (isLocalPlayer)
            {
                ClampToArea();
            }
        }

        /// <summary>
        /// 지역 내부로 위치 제한
        /// </summary>
        private void ClampToArea()
        {
            if (Core.GameManager.Instance == null) return;

            GameState currentState = Core.GameManager.Instance.CurrentState;

            if (currentState == GameState.Farming)
            {
                // 파밍 지역으로 제한
                if (assignedArea != null)
                {
                    Vector2 clampedPos = assignedArea.ClampToArea(transform.position);
                    if (Vector2.Distance(transform.position, clampedPos) > 0.01f)
                    {
                        transform.position = clampedPos;
                        if (rb != null)
                        {
                            rb.velocity = Vector2.zero;
                        }
                    }
                }
            }
            else if (currentState == GameState.Boss)
            {
                // 보스 지역으로 제한
                if (bossArea == null && AreaManager.Instance != null)
                {
                    bossArea = AreaManager.Instance.GetBossArea();
                }

                if (bossArea != null)
                {
                    Vector2 clampedPos = bossArea.ClampToArea(transform.position);
                    if (Vector2.Distance(transform.position, clampedPos) > 0.01f)
                    {
                        transform.position = clampedPos;
                        if (rb != null)
                        {
                            rb.velocity = Vector2.zero;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 서버에서 받은 플레이어 업데이트 처리
        /// </summary>
        private void HandlePlayerUpdate(PlayerInfo playerInfo)
        {
            if (playerInfo.playerId == playerId)
            {
                targetPosition = playerInfo.Position;
                isPositionSyncing = true;
            }
        }

        /// <summary>
        /// 플레이어 ID 설정
        /// </summary>
        public void SetPlayerId(string id, bool local = false)
        {
            playerId = id;
            isLocalPlayer = local;
            
            if (autoAttack != null)
            {
                autoAttack.SetPlayerId(id, local);
            }

            // 지역 할당
            if (AreaManager.Instance != null)
            {
                // 플레이어 인덱스 계산 (간단히 이름에서 추출하거나 순서대로)
                int areaIndex = GetAreaIndexFromId(id);
                AreaManager.Instance.AssignPlayerToArea(id, areaIndex);
                assignedArea = AreaManager.Instance.GetPlayerArea(id);
            }
        }

        /// <summary>
        /// 플레이어 ID에서 지역 인덱스 계산
        /// </summary>
        private int GetAreaIndexFromId(string id)
        {
            // 간단한 구현: ID에서 숫자 추출 또는 순서대로 할당
            // 실제로는 서버에서 받은 플레이어 순서 사용
            if (int.TryParse(id.Replace("Player_", ""), out int index))
            {
                return index % 6; // 0-5 (6개 지역)
            }
            return 0;
        }

        /// <summary>
        /// 서버로 위치 전송 (로컬 플레이어만)
        /// </summary>
        public void SendPositionToServer()
        {
            if (isLocalPlayer && NetworkManager.Instance != null && NetworkManager.Instance.IsConnected)
            {
                Vector2 position = transform.position;
                Vector2 velocity = rb != null ? rb.velocity : Vector2.zero;
                NetworkManager.Instance.SendPlayerMove(position, velocity, transform.rotation.eulerAngles.z);
            }
        }

        public override void TakeDamage(float damage)
        {
            if (playerStats != null)
            {
                float finalDamage = damage - playerStats.GetDefense();
                finalDamage = Mathf.Max(1f, finalDamage);
                base.TakeDamage(finalDamage);
            }
            else
            {
                base.TakeDamage(damage);
            }
        }

        protected override void OnDeath()
        {
            base.OnDeath();
            Core.GameManager.Instance?.ChangeState(Core.GameState.Waiting);
        }
    }
}
