using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Pets;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 펫 아이템 UI
    /// </summary>
    public class PetItemUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text petGradeText;
        [SerializeField] private Text petCountText;
        [SerializeField] private Image petIcon;
        [SerializeField] private Button spawnButton;
        [SerializeField] private Text mergeInfoText;

        private string petGrade;
        private int petCount;
        private System.Action<string, int> onSpawnCallback;

        public void Setup(string grade, int count, System.Action<string, int> onSpawn)
        {
            petGrade = grade;
            petCount = count;
            onSpawnCallback = onSpawn;

            if (petGradeText != null)
            {
                petGradeText.text = $"{grade} 등급 펫";
            }

            if (petCountText != null)
            {
                petCountText.text = $"보유: {count}개";
            }

            if (mergeInfoText != null)
            {
                int neededForMerge = 5 - (count % 5);
                if (neededForMerge == 5)
                {
                    mergeInfoText.text = "합성 가능!";
                    mergeInfoText.color = Color.green;
                }
                else
                {
                    mergeInfoText.text = $"합성까지 {neededForMerge}개 필요";
                    mergeInfoText.color = Color.yellow;
                }
            }

            if (spawnButton != null)
            {
                spawnButton.interactable = count > 0;
                spawnButton.onClick.RemoveAllListeners();
                spawnButton.onClick.AddListener(() => onSpawnCallback?.Invoke(grade, count));
            }
        }
    }
}

