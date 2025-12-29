using UnityEngine;
using UnityEngine.UI;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 로딩 화면 UI 컨트롤러
    /// </summary>
    public class LoadingUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Slider progressBar;
        [SerializeField] private Text loadingText;
        [SerializeField] private Text progressText;

        [Header("Loading Messages")]
        [SerializeField] private string[] loadingMessages = {
            "게임을 불러오는 중...",
            "데이터를 로드하는 중...",
            "세상을 준비하는 중...",
            "곧 시작됩니다..."
        };

        private float progress = 0f;
        private int currentMessageIndex = 0;
        private float messageChangeInterval = 2f;
        private float messageTimer = 0f;

        private void Start()
        {
            if (progressBar != null)
            {
                progressBar.value = 0f;
            }

            UpdateLoadingMessage();
        }

        private void Update()
        {
            // 로딩 메시지 변경
            messageTimer += Time.deltaTime;
            if (messageTimer >= messageChangeInterval)
            {
                messageTimer = 0f;
                currentMessageIndex = (currentMessageIndex + 1) % loadingMessages.Length;
                UpdateLoadingMessage();
            }

            // 프로그레스 바 업데이트 (실제 로딩 진행률은 SceneManager에서 관리)
            if (progressBar != null)
            {
                progressBar.value = Mathf.Lerp(progressBar.value, progress, Time.deltaTime * 2f);
            }

            if (progressText != null)
            {
                progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
            }
        }

        private void UpdateLoadingMessage()
        {
            if (loadingText != null && loadingMessages.Length > 0)
            {
                loadingText.text = loadingMessages[currentMessageIndex];
            }
        }

        public void SetProgress(float value)
        {
            progress = Mathf.Clamp01(value);
        }
    }
}

