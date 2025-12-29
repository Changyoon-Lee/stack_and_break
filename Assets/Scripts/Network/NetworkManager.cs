using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// NativeWebSocket 패키지 필요: https://github.com/endel/NativeWebSocket
// Unity Package Manager에서 추가: https://github.com/endel/NativeWebSocket.git
#if NATIVE_WEBSOCKET
using NativeWebSocket;
#endif

namespace StackAndBreak.Network
{
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }

        [Header("Network Settings")]
        [SerializeField] private string serverUrl = "ws://localhost:3001";
        [SerializeField] private float reconnectDelay = 3f;
        [SerializeField] private int maxReconnectAttempts = 5;
        [SerializeField] private float pingInterval = 5f;

#if NATIVE_WEBSOCKET
        private WebSocket websocket;
#else
        private object websocket; // WebSocket 타입은 NativeWebSocket 패키지 필요
#endif
        private bool isConnecting = false;
        private bool shouldReconnect = true;
        private int reconnectAttempts = 0;
        private float lastPingTime = 0f;
        private float latency = 0f;

        // 현재 연결 정보
        public string PlayerId { get; private set; }
        public string RoomId { get; private set; }
        public RoomData CurrentRoom { get; private set; }

        // 이벤트
        public event Action OnConnected;
        public event Action OnDisconnected;
        public event Action<NetworkMessage> OnMessageReceived;
        public event Action<string> OnError;
        public event Action<RoomData> OnRoomDataUpdated;
        public event Action<PlayerInfo> OnPlayerJoined;
        public event Action<string> OnPlayerLeft;
        public event Action<GameStateData> OnGameStateUpdated;
        public event Action<float> OnLatencyUpdated;

        public bool IsConnected 
        { 
            get 
            { 
#if NATIVE_WEBSOCKET
                return websocket != null && websocket.State == WebSocketState.Open;
#else
                return websocket != null;
#endif
            } 
        }
        
#if NATIVE_WEBSOCKET
        public WebSocketState ConnectionState => websocket?.State ?? WebSocketState.Closed;
#endif

        public float Latency => latency;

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
        }

        private void Start()
        {
            // 자동 연결은 필요시에만
            // Connect()를 호출하려면 async/await 필요
        }

        private void Update()
        {
#if NATIVE_WEBSOCKET
            if (websocket != null)
            {
                #if !UNITY_WEBGL || UNITY_EDITOR
                websocket.DispatchMessageQueue();
                #endif
            }
#endif

            // Ping 전송
            if (IsConnected && Time.time - lastPingTime >= pingInterval)
            {
                SendPing();
                lastPingTime = Time.time;
            }
        }

        public async System.Threading.Tasks.Task Connect()
        {
#if NATIVE_WEBSOCKET
            if (isConnecting || IsConnected) return;

            isConnecting = true;
            reconnectAttempts = 0;

            try
            {
                websocket = new WebSocket(serverUrl);

                websocket.OnOpen += () =>
                {
                    Debug.Log("WebSocket Connected");
                    isConnecting = false;
                    reconnectAttempts = 0;
                    OnConnected?.Invoke();
                };

                websocket.OnError += (error) =>
                {
                    Debug.LogError($"WebSocket Error: {error}");
                    isConnecting = false;
                    OnError?.Invoke(error);
                    HandleDisconnection();
                };

                websocket.OnClose += (code) =>
                {
                    Debug.Log($"WebSocket Closed: {code}");
                    isConnecting = false;
                    OnDisconnected?.Invoke();
                    HandleDisconnection();
                };

                websocket.OnMessage += (bytes) =>
                {
                    string messageStr = System.Text.Encoding.UTF8.GetString(bytes);
                    HandleMessage(messageStr);
                };

                await websocket.Connect();
            }
            catch (Exception e)
            {
                Debug.LogError($"Connection failed: {e.Message}");
                isConnecting = false;
                HandleDisconnection();
            }
#else
            Debug.LogWarning("NativeWebSocket 패키지가 설치되지 않았습니다. WebSocket 기능을 사용하려면 패키지를 설치해주세요.");
            Debug.LogWarning("Unity Package Manager에서 추가: https://github.com/endel/NativeWebSocket.git");
            await System.Threading.Tasks.Task.CompletedTask;
#endif
        }

        public async void Disconnect()
        {
            shouldReconnect = false;
#if NATIVE_WEBSOCKET
            if (websocket != null)
            {
                await websocket.Close();
            }
#else
            await System.Threading.Tasks.Task.CompletedTask;
#endif
        }

        /// <summary>
        /// 메시지 전송
        /// </summary>
        public void SendMessage(NetworkMessage message)
        {
            string json = JsonUtility.ToJson(message);
            SendMessage(json);
        }

        /// <summary>
        /// 메시지 전송 (문자열)
        /// </summary>
        public new async void SendMessage(string message)
        {
#if NATIVE_WEBSOCKET
            if (IsConnected && websocket != null)
            {
                await websocket.SendText(message);
            }
            else
            {
                Debug.LogWarning("Cannot send message: WebSocket is not connected");
            }
#else
            Debug.LogWarning("NativeWebSocket 패키지가 필요합니다.");
            await System.Threading.Tasks.Task.CompletedTask;
#endif
        }

        /// <summary>
        /// JSON 객체 전송
        /// </summary>
        public void SendJson(object data)
        {
            string json = JsonUtility.ToJson(data);
            SendMessage(json);
        }

        /// <summary>
        /// 메시지 처리
        /// </summary>
        private void HandleMessage(string messageStr)
        {
            try
            {
                NetworkMessage message = JsonUtility.FromJson<NetworkMessage>(messageStr);
                if (message == null)
                {
                    Debug.LogWarning($"Failed to parse message: {messageStr}");
                    return;
                }

                OnMessageReceived?.Invoke(message);

                // 메시지 타입별 처리
                switch (message.type)
                {
                    case ServerMessageType.ROOM_CREATED:
                        HandleRoomCreated(message);
                        break;
                    case ServerMessageType.ROOM_JOINED:
                        HandleRoomJoined(message);
                        break;
                    case ServerMessageType.PLAYER_JOINED:
                        HandlePlayerJoined(message);
                        break;
                    case ServerMessageType.PLAYER_LEFT:
                        HandlePlayerLeft(message);
                        break;
                    case ServerMessageType.GAME_STARTED:
                        HandleGameStarted(message);
                        break;
                    case ServerMessageType.GAME_STATE_UPDATE:
                        HandleGameStateUpdate(message);
                        break;
                    case ServerMessageType.PLAYER_UPDATE:
                        HandlePlayerUpdate(message);
                        break;
                    case ServerMessageType.PONG:
                        HandlePong(message);
                        break;
                    case ServerMessageType.ERROR:
                        HandleError(message);
                        break;
                    default:
                        Debug.Log($"Unhandled message type: {message.type}");
                        break;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error handling message: {e.Message}");
            }
        }

        // 메시지 핸들러들
        private void HandleRoomCreated(NetworkMessage message)
        {
            RoomData roomData = message.GetData<RoomData>();
            CurrentRoom = roomData;
            RoomId = roomData.roomId;
            OnRoomDataUpdated?.Invoke(roomData);
        }

        private void HandleRoomJoined(NetworkMessage message)
        {
            RoomData roomData = message.GetData<RoomData>();
            CurrentRoom = roomData;
            RoomId = roomData.roomId;
            OnRoomDataUpdated?.Invoke(roomData);
        }

        private void HandlePlayerJoined(NetworkMessage message)
        {
            PlayerInfo playerInfo = message.GetData<PlayerInfo>();
            OnPlayerJoined?.Invoke(playerInfo);
            
            if (CurrentRoom != null && CurrentRoom.players != null)
            {
                if (!CurrentRoom.players.Exists(p => p.playerId == playerInfo.playerId))
                {
                    CurrentRoom.players.Add(playerInfo);
                }
                OnRoomDataUpdated?.Invoke(CurrentRoom);
            }
        }

        private void HandlePlayerLeft(NetworkMessage message)
        {
            string playerId = message.GetData<PlayerInfo>().playerId;
            OnPlayerLeft?.Invoke(playerId);
            
            if (CurrentRoom != null && CurrentRoom.players != null)
            {
                CurrentRoom.players.RemoveAll(p => p.playerId == playerId);
                OnRoomDataUpdated?.Invoke(CurrentRoom);
            }
        }

        private void HandleGameStarted(NetworkMessage message)
        {
            Debug.Log("Game started!");
            // 게임 시작 처리
        }

        private void HandleGameStateUpdate(NetworkMessage message)
        {
            GameStateData gameState = message.GetData<GameStateData>();
            OnGameStateUpdated?.Invoke(gameState);
        }

        private void HandlePlayerUpdate(NetworkMessage message)
        {
            PlayerInfo playerInfo = message.GetData<PlayerInfo>();
            // 플레이어 업데이트 처리
        }

        private void HandlePong(NetworkMessage message)
        {
            long serverTimestamp = message.timestamp;
            long currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            latency = (currentTime - serverTimestamp) / 2f; // 왕복 시간의 절반
            OnLatencyUpdated?.Invoke(latency);
        }

        private void HandleError(NetworkMessage message)
        {
            ErrorData error = message.GetData<ErrorData>();
            Debug.LogError($"Server Error: {error.errorCode} - {error.errorMessage}");
            OnError?.Invoke(error.errorMessage);
        }

        // 편의 메서드들
        public void SendPing()
        {
            NetworkMessage ping = new NetworkMessage(ClientMessageType.PING, new { });
            SendMessage(ping);
        }

        public void CreateRoom(string roomName, int maxPlayers, string playerName)
        {
            CreateRoomData data = new CreateRoomData
            {
                roomName = roomName,
                maxPlayers = maxPlayers,
                playerName = playerName
            };
            NetworkMessage message = new NetworkMessage(ClientMessageType.CREATE_ROOM, data);
            SendMessage(message);
        }

        public void JoinRoom(string roomId, string playerName)
        {
            JoinRoomData data = new JoinRoomData
            {
                roomId = roomId,
                playerName = playerName
            };
            NetworkMessage message = new NetworkMessage(ClientMessageType.JOIN_ROOM, data);
            SendMessage(message);
        }

        public void LeaveRoom()
        {
            NetworkMessage message = new NetworkMessage(ClientMessageType.LEAVE_ROOM, new { });
            SendMessage(message);
            RoomId = null;
            CurrentRoom = null;
        }

        public void SetPlayerReady(bool ready)
        {
            NetworkMessage message = new NetworkMessage(ClientMessageType.PLAYER_READY, new { ready = ready });
            SendMessage(message);
        }

        public void SendPlayerMove(Vector2 position, Vector2 velocity, float rotation)
        {
            PlayerMoveData data = new PlayerMoveData
            {
                Position = position,
                Velocity = velocity,
                rotation = rotation
            };
            NetworkMessage message = new NetworkMessage(ClientMessageType.PLAYER_MOVE, data);
            SendMessage(message);
        }

        public void SendPlayerAttack(Vector2 position, Vector2 direction, float damage)
        {
            PlayerAttackData data = new PlayerAttackData
            {
                Position = position,
                Direction = direction,
                damage = damage
            };
            NetworkMessage message = new NetworkMessage(ClientMessageType.PLAYER_ATTACK, data);
            SendMessage(message);
        }

        private void HandleDisconnection()
        {
            if (shouldReconnect && reconnectAttempts < maxReconnectAttempts)
            {
                StartCoroutine(ReconnectCoroutine());
            }
        }

        private IEnumerator ReconnectCoroutine()
        {
            reconnectAttempts++;
            Debug.Log($"Attempting to reconnect... ({reconnectAttempts}/{maxReconnectAttempts})");

            yield return new WaitForSeconds(reconnectDelay);

            if (shouldReconnect && !IsConnected)
            {
                // Fire and forget - 재연결은 백그라운드에서 처리
                _ = Connect();
            }
        }

        private async void OnApplicationQuit()
        {
#if NATIVE_WEBSOCKET
            await websocket?.Close();
#else
            await System.Threading.Tasks.Task.CompletedTask;
#endif
        }
    }
}
