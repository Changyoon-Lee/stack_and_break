using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Player;
using StackAndBreak.Data;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 플레이어 정보 UI (탭 키로 표시)
    /// </summary>
    public class PlayerInfoUI : UIPanel
    {
        [Header("UI References")]
        [SerializeField] private KeyCode toggleKey = KeyCode.Tab;
        [SerializeField] private GameObject playerInfoPanel;
        [SerializeField] private Transform playerListContainer;
        [SerializeField] private GameObject playerInfoItemPrefab;

        [Header("Local Player Info")]
        [SerializeField] private Text localPlayerNameText;
        [SerializeField] private Text localPlayerLevelText;
        [SerializeField] private Text localPlayerExpText;
        [SerializeField] private Text localPlayerKeysText;
        [SerializeField] private Text localPlayerBoxLevelText;
        [SerializeField] private Text localPlayerWeaponText;
        [SerializeField] private Text localPlayerAttackText;
        [SerializeField] private Text localPlayerAttackSpeedText;
        [SerializeField] private Transform localPlayerCardsContainer;

        private PlayerController localPlayer;
        private PlayerStats localPlayerStats;
        private bool isVisible = false;

        protected override void Awake()
        {
            base.Awake();
            startVisible = false;
        }

        private void Start()
        {
            if (playerInfoPanel != null)
            {
                playerInfoPanel.SetActive(false);
            }

            // 로컬 플레이어 찾기
            FindLocalPlayer();
        }

        private void Update()
        {
            // 탭 키로 토글
            if (Input.GetKeyDown(toggleKey))
            {
                Toggle();
            }

            // 로컬 플레이어 정보 업데이트
            if (isVisible && localPlayerStats != null)
            {
                UpdateLocalPlayerInfo();
            }
        }

        private void FindLocalPlayer()
        {
            PlayerController[] players = FindObjectsOfType<PlayerController>();
            foreach (var player in players)
            {
                if (player.IsLocalPlayer)
                {
                    localPlayer = player;
                    localPlayerStats = player.Stats;
                    break;
                }
            }
        }

        public override void Show()
        {
            base.Show();
            isVisible = true;
            if (playerInfoPanel != null)
            {
                playerInfoPanel.SetActive(true);
            }
            UpdateAllPlayerInfo();
        }

        public override void Hide()
        {
            base.Hide();
            isVisible = false;
            if (playerInfoPanel != null)
            {
                playerInfoPanel.SetActive(false);
            }
        }

        private void UpdateAllPlayerInfo()
        {
            UpdateLocalPlayerInfo();
            UpdateOtherPlayersInfo();
        }

        private void UpdateLocalPlayerInfo()
        {
            if (localPlayerStats == null) return;

            if (localPlayerNameText != null)
            {
                localPlayerNameText.text = $"플레이어: {localPlayer?.PlayerId ?? "Unknown"}";
            }

            if (localPlayerLevelText != null)
            {
                localPlayerLevelText.text = $"레벨: {localPlayerStats.Level}";
            }

            if (localPlayerExpText != null)
            {
                localPlayerExpText.text = $"경험치: {localPlayerStats.Experience:F0} / {localPlayerStats.ExperienceToNextLevel:F0}";
            }

            if (localPlayerKeysText != null)
            {
                localPlayerKeysText.text = $"키: {localPlayerStats.Keys}";
            }

            if (localPlayerBoxLevelText != null)
            {
                localPlayerBoxLevelText.text = $"상자 레벨: {localPlayerStats.BoxLevel}";
            }

            if (localPlayerWeaponText != null)
            {
                // TODO: 무기 정보 표시
                localPlayerWeaponText.text = "무기: 없음";
            }

            if (localPlayerAttackText != null)
            {
                localPlayerAttackText.text = $"공격력: {localPlayerStats.GetAttackPower():F1}";
            }

            if (localPlayerAttackSpeedText != null)
            {
                localPlayerAttackSpeedText.text = $"공격 속도: {localPlayerStats.GetAttackSpeed():F2}";
            }

            // 카드 정보 업데이트
            UpdateCardsInfo();
        }

        private void UpdateCardsInfo()
        {
            if (localPlayerCardsContainer == null) return;

            // 기존 카드 UI 제거
            foreach (Transform child in localPlayerCardsContainer)
            {
                Destroy(child.gameObject);
            }

            // TODO: 카드 시스템과 통합하여 카드 목록 표시
            // 현재는 플레이스홀더
        }

        private void UpdateOtherPlayersInfo()
        {
            if (playerListContainer == null || playerInfoItemPrefab == null) return;

            // 기존 플레이어 아이템 제거
            foreach (Transform child in playerListContainer)
            {
                Destroy(child.gameObject);
            }

            // 다른 플레이어들 정보 표시
            PlayerController[] players = FindObjectsOfType<PlayerController>();
            foreach (var player in players)
            {
                if (player.IsLocalPlayer) continue;

                GameObject playerItem = Instantiate(playerInfoItemPrefab, playerListContainer);
                PlayerInfoItemUI itemUI = playerItem.GetComponent<PlayerInfoItemUI>();
                if (itemUI != null)
                {
                    itemUI.Setup(player);
                }
            }
        }
    }
}

