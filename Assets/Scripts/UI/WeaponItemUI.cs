using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Inventory;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 무기 아이템 UI
    /// </summary>
    public class WeaponItemUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text weaponNameText;
        [SerializeField] private Text weaponGradeText;
        [SerializeField] private Image weaponIcon;
        [SerializeField] private Button equipButton;
        [SerializeField] private GameObject equippedIndicator;

        private WeaponItem weaponItem;
        private System.Action<WeaponItem> onEquipCallback;

        public void Setup(WeaponItem weapon, bool isEquipped, System.Action<WeaponItem> onEquip)
        {
            weaponItem = weapon;
            onEquipCallback = onEquip;

            if (weaponNameText != null)
            {
                weaponNameText.text = weapon.weaponType;
            }

            if (weaponGradeText != null)
            {
                weaponGradeText.text = weapon.weaponGrade;
            }

            if (equippedIndicator != null)
            {
                equippedIndicator.SetActive(isEquipped);
            }

            if (equipButton != null)
            {
                equipButton.interactable = !isEquipped;
                equipButton.onClick.RemoveAllListeners();
                equipButton.onClick.AddListener(() => onEquipCallback?.Invoke(weapon));
            }
        }
    }
}

