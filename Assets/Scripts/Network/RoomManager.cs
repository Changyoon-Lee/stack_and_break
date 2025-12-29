using System;
using System.Collections.Generic;
using UnityEngine;

namespace StackAndBreak.Network
{
    /// <summary>
    /// 방 관리 시스템
    /// </summary>
    public class RoomManager : MonoBehaviour
    {
        public static RoomManager Instance { get; private set; }

        [Header("Room Settings")]
        [SerializeField] private int defaultMaxPlayers = 6;
        [SerializeField] private string defaultPlayerName = "Player";

        private string currentPlayerName;
        private List<RoomData> availableRooms = new List<RoomData>();

        // 이벤트
        public event Action<RoomData> OnRoomCreated;
        public event Action<RoomData> OnRoomJoined;
        public event Action OnRoomLeft;
        public event Action<List<RoomData>> OnAvailableRoomsUpdated;

        public RoomData CurrentRoom => NetworkManager.Instance?.CurrentRoom;
        public bool IsInRoom => CurrentRoom != null;
        public List<RoomData> AvailableRooms => availableRooms;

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

            currentPlayerName = defaultPlayerName;
        }

        private void Start()
        {
            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.OnRoomDataUpdated += HandleRoomDataUpdated;
                NetworkManager.Instance.OnPlayerJoined += HandlePlayerJoined;
                NetworkManager.Instance.OnPlayerLeft += HandlePlayerLeft;
            }
        }

        private void OnDestroy()
        {
            if (NetworkManager.Instance != null)
            {
                NetworkManager.Instance.OnRoomDataUpdated -= HandleRoomDataUpdated;
                NetworkManager.Instance.OnPlayerJoined -= HandlePlayerJoined;
                NetworkManager.Instance.OnPlayerLeft -= HandlePlayerLeft;
            }
        }

        /// <summary>
        /// 방 생성
        /// </summary>
        public void CreateRoom(string roomName = null, int maxPlayers = -1)
        {
            if (!NetworkManager.Instance.IsConnected)
            {
                Debug.LogError("Not connected to server");
                return;
            }

            if (IsInRoom)
            {
                Debug.LogWarning("Already in a room");
                return;
            }

            if (string.IsNullOrEmpty(roomName))
            {
                roomName = $"{currentPlayerName}'s Room";
            }

            if (maxPlayers < 1)
            {
                maxPlayers = defaultMaxPlayers;
            }

            NetworkManager.Instance.CreateRoom(roomName, maxPlayers, currentPlayerName);
        }

        /// <summary>
        /// 방 참여
        /// </summary>
        public void JoinRoom(string roomId)
        {
            if (!NetworkManager.Instance.IsConnected)
            {
                Debug.LogError("Not connected to server");
                return;
            }

            if (IsInRoom)
            {
                Debug.LogWarning("Already in a room");
                return;
            }

            NetworkManager.Instance.JoinRoom(roomId, currentPlayerName);
        }

        /// <summary>
        /// 방 나가기
        /// </summary>
        public void LeaveRoom()
        {
            if (!IsInRoom)
            {
                Debug.LogWarning("Not in a room");
                return;
            }

            NetworkManager.Instance.LeaveRoom();
            OnRoomLeft?.Invoke();
        }

        /// <summary>
        /// 플레이어 준비 상태 변경
        /// </summary>
        public void SetReady(bool ready)
        {
            if (!IsInRoom)
            {
                Debug.LogWarning("Not in a room");
                return;
            }

            NetworkManager.Instance.SetPlayerReady(ready);
        }

        /// <summary>
        /// 게임 시작 요청
        /// </summary>
        public void StartGame()
        {
            if (!IsInRoom)
            {
                Debug.LogWarning("Not in a room");
                return;
            }

            // 서버에서 게임 시작 권한 확인 필요
            // 여기서는 모든 플레이어가 준비되었는지만 확인
            if (CurrentRoom != null && CurrentRoom.players != null)
            {
                bool allReady = true;
                foreach (var player in CurrentRoom.players)
                {
                    if (!player.isReady)
                    {
                        allReady = false;
                        break;
                    }
                }

                if (allReady && CurrentRoom.players.Count >= 1)
                {
                    // 게임 시작 메시지 전송 (서버에서 처리)
                    Debug.Log("All players ready, requesting game start");
                }
                else
                {
                    Debug.LogWarning("Not all players are ready");
                }
            }
        }

        public void SetPlayerName(string name)
        {
            currentPlayerName = string.IsNullOrEmpty(name) ? defaultPlayerName : name;
        }

        private void HandleRoomDataUpdated(RoomData roomData)
        {
            if (roomData != null)
            {
                if (roomData.roomId == CurrentRoom?.roomId)
                {
                    OnRoomJoined?.Invoke(roomData);
                }
            }
        }

        private void HandlePlayerJoined(PlayerInfo playerInfo)
        {
            Debug.Log($"Player joined: {playerInfo.playerName}");
        }

        private void HandlePlayerLeft(string playerId)
        {
            Debug.Log($"Player left: {playerId}");
        }
    }
}

