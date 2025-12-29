using System;
using System.Collections.Generic;
using UnityEngine;

namespace StackAndBreak.Network
{
    /// <summary>
    /// 네트워크 메시지 프로토콜 정의
    /// </summary>
    
    [Serializable]
    public class NetworkMessage
    {
        public string type;
        public string data;
        public long timestamp;

        public NetworkMessage(string messageType, object messageData)
        {
            type = messageType;
            data = JsonUtility.ToJson(messageData);
            timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        public T GetData<T>()
        {
            return JsonUtility.FromJson<T>(data);
        }
    }

    // 클라이언트 -> 서버 메시지 타입들
    public static class ClientMessageType
    {
        public const string CREATE_ROOM = "create_room";
        public const string JOIN_ROOM = "join_room";
        public const string LEAVE_ROOM = "leave_room";
        public const string START_GAME = "start_game";
        public const string PLAYER_READY = "player_ready";
        public const string PLAYER_ATTACK = "player_attack";
        public const string PLAYER_MOVE = "player_move";
        public const string PLAYER_POSITION = "player_position";
        public const string SELECT_CARD = "select_card";
        public const string PING = "ping";
    }

    // 서버 -> 클라이언트 메시지 타입들
    public static class ServerMessageType
    {
        public const string ROOM_CREATED = "room_created";
        public const string ROOM_JOINED = "room_joined";
        public const string ROOM_LEFT = "room_left";
        public const string PLAYER_JOINED = "player_joined";
        public const string PLAYER_LEFT = "player_left";
        public const string PLAYER_READY_STATE = "player_ready_state";
        public const string GAME_STARTED = "game_started";
        public const string GAME_STATE_UPDATE = "game_state_update";
        public const string PLAYER_UPDATE = "player_update";
        public const string BOX_SPAWNED = "box_spawned";
        public const string BOX_DESTROYED = "box_destroyed";
        public const string BOSS_SPAWNED = "boss_spawned";
        public const string BOSS_UPDATE = "boss_update";
        public const string PONG = "pong";
        public const string ERROR = "error";
    }

    // 메시지 데이터 클래스들
    [Serializable]
    public class CreateRoomData
    {
        public string roomName;
        public int maxPlayers;
        public string playerName;
    }

    [Serializable]
    public class JoinRoomData
    {
        public string roomId;
        public string playerName;
    }

    [Serializable]
    public class RoomData
    {
        public string roomId;
        public string roomName;
        public int maxPlayers;
        public List<PlayerInfo> players;
        public bool isGameStarted;
    }

    [Serializable]
    public class PlayerInfo
    {
        public string playerId;
        public string playerName;
        public bool isReady;
        public int playerIndex;
        public float positionX;
        public float positionY;
        public float rotation;

        public Vector2 Position
        {
            get => new Vector2(positionX, positionY);
            set
            {
                positionX = value.x;
                positionY = value.y;
            }
        }
    }

    [Serializable]
    public class PlayerMoveData
    {
        public float positionX;
        public float positionY;
        public float velocityX;
        public float velocityY;
        public float rotation;

        public Vector2 Position
        {
            get => new Vector2(positionX, positionY);
            set
            {
                positionX = value.x;
                positionY = value.y;
            }
        }

        public Vector2 Velocity
        {
            get => new Vector2(velocityX, velocityY);
            set
            {
                velocityX = value.x;
                velocityY = value.y;
            }
        }
    }

    [Serializable]
    public class PlayerAttackData
    {
        public float positionX;
        public float positionY;
        public float directionX;
        public float directionY;
        public float damage;

        public Vector2 Position
        {
            get => new Vector2(positionX, positionY);
            set
            {
                positionX = value.x;
                positionY = value.y;
            }
        }

        public Vector2 Direction
        {
            get => new Vector2(directionX, directionY);
            set
            {
                directionX = value.x;
                directionY = value.y;
            }
        }
    }

    [Serializable]
    public class GameStateData
    {
        public string gameState; // "waiting", "farming", "boss"
        public float stateTimer;
        public int currentBossIndex;
        public float farmingTimeRemaining;
    }

    [Serializable]
    public class ErrorData
    {
        public string errorCode;
        public string errorMessage;
    }
}

