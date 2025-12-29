using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Player;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 다른 플레이어 정보 아이템 UI
    /// </summary>
    public class PlayerInfoItemUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text playerNameText;
        [SerializeField] private Text playerLevelText;
        [SerializeField] private Text playerWeaponText;
        [SerializeField] private Text playerAttackText;
        [SerializeField] private Button observeButton;

        private PlayerController player;

        public void Setup(PlayerController playerController)
        {
            player = playerController;

            if (playerNameText != null)
            {
                playerNameText.text = playerController.PlayerId;
            }

            if (playerLevelText != null && playerController.Stats != null)
            {
                playerLevelText.text = $"Lv.{playerController.Stats.Level}";
            }

            if (playerWeaponText != null)
            {
                // TODO: 무기 정보 표시
                playerWeaponText.text = "무기: 없음";
            }

            if (playerAttackText != null && playerController.Stats != null)
            {
                playerAttackText.text = $"공격력: {playerController.Stats.GetAttackPower():F1}";
            }

            if (observeButton != null)
            {
                observeButton.onClick.RemoveAllListeners();
                observeButton.onClick.AddListener(() => OnObserveButtonClicked());
            }
        }

        private void OnObserveButtonClicked()
        {
            // 관찰 모드로 전환
            CameraController cameraController = FindObjectOfType<CameraController>();
            if (cameraController != null && player != null)
            {
                cameraController.SetObserveTarget(player.transform);
            }
        }
    }
}

