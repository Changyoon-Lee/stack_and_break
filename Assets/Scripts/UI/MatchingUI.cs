using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Network;
using StackAndBreak.UI;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 매칭 UI (방 생성, 참여, 플레이어 리스트)
    /// </summary>
    public class MatchingUI : UIPanel
    {
        [Header("UI Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject createRoomPanel;
        [SerializeField] private GameObject roomListPanel;
        [SerializeField] private GameObject roomLobbyPanel;

        [Header("Create Room UI")]
        [SerializeField] private InputField roomNameInput;
        [SerializeField] private InputField playerNameInput;
        [SerializeField] private Dropdown maxPlayersDropdown;
        [SerializeField] private Button createRoomButton;
        [SerializeField] private Button backFromCreateButton;

        [Header("Room List UI")]
        [SerializeField] private Transform roomListContainer;
        [SerializeField] private GameObject roomItemPrefab;
        [SerializeField] private Button refreshRoomListButton;
        [SerializeField] private Button backFromListButton;

        [Header("Room Lobby UI")]
        [SerializeField] private Text roomNameText;
        [SerializeField] private Text roomIdText;
        [SerializeField] private Transform playerListContainer;
        [SerializeField] private GameObject playerItemPrefab;
        [SerializeField] private Button readyButton;
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button leaveRoomButton;
        [SerializeField] private Text readyButtonText;

        private List<GameObject> roomItemInstances = new List<GameObject>();
        private List<GameObject> playerItemInstances = new List<GameObject>();
        private bool isReady = false;

        protected override void Awake()
        {
            base.Awake();
            InitializeUI();
        }

        private void Start()
        {
            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.OnRoomDataUpdated += UpdateRoomLobby;
                NetworkManager.Instance.OnPlayerJoined += OnPlayerJoined;
                NetworkManager.Instance.OnPlayerLeft += OnPlayerLeft;
            }

            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.OnRoomJoined += OnRoomJoined;
                RoomManager.Instance.OnRoomLeft += OnRoomLeft;
            }

            ShowMainPanel();
        }

        private void OnDestroy()
        {
            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.OnRoomDataUpdated -= UpdateRoomLobby;
                NetworkManager.Instance.OnPlayerJoined -= OnPlayerJoined;
                NetworkManager.Instance.OnPlayerLeft -= OnPlayerLeft;
            }

            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.OnRoomJoined -= OnRoomJoined;
                RoomManager.Instance.OnRoomLeft -= OnRoomLeft;
            }
        }

        private void InitializeUI()
        {
            // Create Room UI
            if (createRoomButton != null)
            {
                createRoomButton.onClick.AddListener(OnCreateRoomClicked);
            }

            if (backFromCreateButton != null)
            {
                backFromCreateButton.onClick.AddListener(ShowMainPanel);
            }

            // Room List UI
            if (refreshRoomListButton != null)
            {
                refreshRoomListButton.onClick.AddListener(RefreshRoomList);
            }

            if (backFromListButton != null)
            {
                backFromListButton.onClick.AddListener(ShowMainPanel);
            }

            // Room Lobby UI
            if (readyButton != null)
            {
                readyButton.onClick.AddListener(OnReadyClicked);
            }

            if (startGameButton != null)
            {
                startGameButton.onClick.AddListener(OnStartGameClicked);
            }

            if (leaveRoomButton != null)
            {
                leaveRoomButton.onClick.AddListener(OnLeaveRoomClicked);
            }

            // Max Players Dropdown
            if (maxPlayersDropdown != null)
            {
                maxPlayersDropdown.ClearOptions();
                List<string> options = new List<string>();
                for (int i = 1; i <= 6; i++)
                {
                    options.Add($"{i}명");
                }
                maxPlayersDropdown.AddOptions(options);
                maxPlayersDropdown.value = 5; // 기본값 6명
            }
        }

        #region Panel Management

        public void ShowMainPanel()
        {
            SetPanelActive(mainPanel, true);
            SetPanelActive(createRoomPanel, false);
            SetPanelActive(roomListPanel, false);
            SetPanelActive(roomLobbyPanel, false);
        }

        public void ShowCreateRoomPanel()
        {
            SetPanelActive(mainPanel, false);
            SetPanelActive(createRoomPanel, true);
            SetPanelActive(roomListPanel, false);
            SetPanelActive(roomLobbyPanel, false);
        }

        public void ShowRoomListPanel()
        {
            SetPanelActive(mainPanel, false);
            SetPanelActive(createRoomPanel, false);
            SetPanelActive(roomListPanel, true);
            SetPanelActive(roomLobbyPanel, false);
            RefreshRoomList();
        }

        public void ShowRoomLobby()
        {
            SetPanelActive(mainPanel, false);
            SetPanelActive(createRoomPanel, false);
            SetPanelActive(roomListPanel, false);
            SetPanelActive(roomLobbyPanel, true);
            UpdateRoomLobby(RoomManager.Instance?.CurrentRoom);
        }

        private void SetPanelActive(GameObject panel, bool active)
        {
            if (panel != null)
            {
                panel.SetActive(active);
            }
        }

        #endregion

        #region Create Room

        private void OnCreateRoomClicked()
        {
            string roomName = roomNameInput != null ? roomNameInput.text : "";
            string playerName = playerNameInput != null ? playerNameInput.text : "";
            int maxPlayers = maxPlayersDropdown != null ? maxPlayersDropdown.value + 1 : 6;

            if (string.IsNullOrEmpty(roomName))
            {
                roomName = $"{playerName}'s Room";
            }

            if (string.IsNullOrEmpty(playerName))
            {
                playerName = "Player";
            }

            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.SetPlayerName(playerName);
                RoomManager.Instance.CreateRoom(roomName, maxPlayers);
            }
        }

        #endregion

        #region Room List

        private void RefreshRoomList()
        {
            // 서버에서 방 목록을 받아오는 로직 필요
            // 현재는 예시로 빈 리스트 표시
            ClearRoomList();

            // TODO: 서버에서 방 목록 요청
            // NetworkManager.Instance.RequestRoomList();
        }

        private void ClearRoomList()
        {
            foreach (var item in roomItemInstances)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }
            roomItemInstances.Clear();
        }

        public void UpdateRoomList(List<RoomData> rooms)
        {
            ClearRoomList();

            if (roomListContainer == null || roomItemPrefab == null) return;

            foreach (var room in rooms)
            {
                GameObject roomItem = Instantiate(roomItemPrefab, roomListContainer);
                roomItemInstances.Add(roomItem);

                // RoomItem 컴포넌트가 있다고 가정
                RoomItemUI roomItemUI = roomItem.GetComponent<RoomItemUI>();
                if (roomItemUI != null)
                {
                    roomItemUI.Setup(room, OnRoomItemClicked);
                }
            }
        }

        private void OnRoomItemClicked(string roomId)
        {
            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.JoinRoom(roomId);
            }
        }

        #endregion

        #region Room Lobby

        private void OnRoomJoined(RoomData roomData)
        {
            ShowRoomLobby();
        }

        private void OnRoomLeft()
        {
            isReady = false;
            ShowMainPanel();
        }

        private void UpdateRoomLobby(RoomData roomData)
        {
            if (roomData == null) return;

            if (roomNameText != null)
            {
                roomNameText.text = roomData.roomName;
            }

            if (roomIdText != null)
            {
                roomIdText.text = $"방 ID: {roomData.roomId}";
            }

            UpdatePlayerList(roomData.players);
            UpdateStartButton(roomData);
        }

        private void UpdatePlayerList(List<PlayerInfo> players)
        {
            if (playerListContainer == null || playerItemPrefab == null) return;

            // 기존 플레이어 아이템 제거
            foreach (var item in playerItemInstances)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }
            playerItemInstances.Clear();

            // 플레이어 아이템 생성
            if (players != null)
            {
                foreach (var player in players)
                {
                    GameObject playerItem = Instantiate(playerItemPrefab, playerListContainer);
                    playerItemInstances.Add(playerItem);

                    // PlayerItem 컴포넌트가 있다고 가정
                    PlayerItemUI playerItemUI = playerItem.GetComponent<PlayerItemUI>();
                    if (playerItemUI != null)
                    {
                        playerItemUI.Setup(player);
                    }
                }
            }
        }

        private void UpdateStartButton(RoomData roomData)
        {
            if (startGameButton == null) return;

            bool canStart = false;
            if (roomData != null && roomData.players != null)
            {
                bool allReady = true;
                foreach (var player in roomData.players)
                {
                    if (!player.isReady)
                    {
                        allReady = false;
                        break;
                    }
                }
                canStart = allReady && roomData.players.Count >= 1;
            }

            startGameButton.interactable = canStart;
        }

        private void OnPlayerJoined(PlayerInfo playerInfo)
        {
            UpdateRoomLobby(RoomManager.Instance?.CurrentRoom);
        }

        private void OnPlayerLeft(string playerId)
        {
            UpdateRoomLobby(RoomManager.Instance?.CurrentRoom);
        }

        private void OnReadyClicked()
        {
            isReady = !isReady;
            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.SetReady(isReady);
            }

            if (readyButtonText != null)
            {
                readyButtonText.text = isReady ? "준비 취소" : "준비";
            }
        }

        private void OnStartGameClicked()
        {
            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.StartGame();
            }
        }

        private void OnLeaveRoomClicked()
        {
            if (RoomManager.Instance != null)
            {
                RoomManager.Instance.LeaveRoom();
            }
        }

        #endregion
    }
}

