using UnityEngine;
using UnityEngine.UI;

namespace StackAndBreak.UI
{
    public class BossHUD : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Text hpText;
        [SerializeField] private Text bossNameText;

        private void Awake()
        {
            if (hpSlider != null)
            {
                hpSlider.minValue = 0f;
                hpSlider.maxValue = 1f;
            }
        }

        public void UpdateHP(float currentHP, float maxHP)
        {
            if (hpSlider != null)
            {
                hpSlider.value = currentHP / maxHP;
            }

            if (hpText != null)
            {
                hpText.text = $"{currentHP:F0} / {maxHP:F0}";
            }
        }

        public void SetBossName(string name)
        {
            if (bossNameText != null)
            {
                bossNameText.text = name;
            }
        }
    }
}

