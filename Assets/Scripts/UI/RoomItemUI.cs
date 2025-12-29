using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Network;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 방 목록 아이템 UI
    /// </summary>
    public class RoomItemUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text roomNameText;
        [SerializeField] private Text playerCountText;
        [SerializeField] private Text roomIdText;
        [SerializeField] private Button joinButton;

        private RoomData roomData;
        private System.Action<string> onJoinCallback;

        public void Setup(RoomData room, System.Action<string> onJoin)
        {
            roomData = room;
            onJoinCallback = onJoin;

            if (roomNameText != null)
            {
                roomNameText.text = room.roomName;
            }

            if (playerCountText != null)
            {
                int currentPlayers = room.players != null ? room.players.Count : 0;
                playerCountText.text = $"{currentPlayers}/{room.maxPlayers}";
            }

            if (roomIdText != null)
            {
                roomIdText.text = room.roomId;
            }

            if (joinButton != null)
            {
                joinButton.onClick.RemoveAllListeners();
                joinButton.onClick.AddListener(() => onJoinCallback?.Invoke(room.roomId));
                
                // 방이 가득 찼으면 버튼 비활성화
                int currentPlayers = room.players != null ? room.players.Count : 0;
                joinButton.interactable = currentPlayers < room.maxPlayers && !room.isGameStarted;
            }
        }
    }
}

