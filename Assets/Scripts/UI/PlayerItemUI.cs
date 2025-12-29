using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Network;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 플레이어 목록 아이템 UI
    /// </summary>
    public class PlayerItemUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text playerNameText;
        [SerializeField] private Text playerIndexText;
        [SerializeField] private Image readyIcon;
        [SerializeField] private Color readyColor = Color.green;
        [SerializeField] private Color notReadyColor = Color.red;

        private PlayerInfo playerInfo;

        public void Setup(PlayerInfo player)
        {
            playerInfo = player;

            if (playerNameText != null)
            {
                playerNameText.text = player.playerName;
            }

            if (playerIndexText != null)
            {
                playerIndexText.text = $"#{player.playerIndex + 1}";
            }

            if (readyIcon != null)
            {
                readyIcon.color = player.isReady ? readyColor : notReadyColor;
            }
        }
    }
}

