using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Data;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 메인 메뉴 UI 컨트롤러
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject loadingPanel;

        private void Start()
        {
            InitializeButtons();
            
            // 데이터 로드 대기
            if (DataManager.Instance != null)
            {
                if (DataManager.Instance.IsDataLoaded)
                {
                    OnDataLoaded();
                }
                else
                {
                    DataManager.Instance.OnDataLoaded += OnDataLoaded;
                }
            }
            else
            {
                // DataManager가 없으면 바로 활성화
                OnDataLoaded();
            }
        }

        private void InitializeButtons()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayButtonClicked);
                playButton.interactable = false; // 데이터 로드 전까지 비활성화
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(OnSettingsButtonClicked);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(OnQuitButtonClicked);
            }
        }

        private void OnDataLoaded()
        {
            if (playButton != null)
            {
                playButton.interactable = true;
            }

            if (loadingPanel != null)
            {
                loadingPanel.SetActive(false);
            }
        }

        private void OnPlayButtonClicked()
        {
            Debug.Log("Play button clicked");
            // 매칭 UI 표시
            MatchingUI matchingUI = FindObjectOfType<MatchingUI>();
            if (matchingUI != null)
            {
                matchingUI.Show();
                matchingUI.ShowMainPanel();
            }
            else
            {
                Debug.LogWarning("MatchingUI not found. Loading game scene directly.");
                if (GameSceneManager.Instance != null)
                {
                    GameSceneManager.Instance.LoadGame();
                }
                else
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene("Main");
                }
            }
        }

        private void OnSettingsButtonClicked()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(!settingsPanel.activeSelf);
            }
        }

        private void OnQuitButtonClicked()
        {
            Debug.Log("Quit button clicked");
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
    }
}

