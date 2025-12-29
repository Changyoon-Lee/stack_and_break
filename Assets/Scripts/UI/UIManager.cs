using UnityEngine;

namespace StackAndBreak.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private CardSelectionUI cardSelectionUI;
        [SerializeField] private BossHUD bossHUD;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void ShowCardSelection()
        {
            if (cardSelectionUI != null)
            {
                cardSelectionUI.Show();
            }
        }

        public void HideCardSelection()
        {
            if (cardSelectionUI != null)
            {
                cardSelectionUI.Hide();
            }
        }

        public void UpdateBossHUD(float currentHP, float maxHP)
        {
            if (bossHUD != null)
            {
                bossHUD.UpdateHP(currentHP, maxHP);
            }
        }
    }
}

