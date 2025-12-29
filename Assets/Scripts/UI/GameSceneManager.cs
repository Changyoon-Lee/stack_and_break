using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 씬 전환을 관리하는 매니저
    /// </summary>
    public class GameSceneManager : MonoBehaviour
    {
        public static GameSceneManager Instance { get; private set; }

        [Header("Scene Names")]
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string gameScene = "Main";
        [SerializeField] private string loadingScene = "Loading";

        private string targetScene;
        private bool isLoading = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 씬 전환 (로딩 화면 없이)
        /// </summary>
        public void LoadScene(string sceneName)
        {
            if (isLoading) return;
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }

        /// <summary>
        /// 씬 전환 (로딩 화면 포함)
        /// </summary>
        public void LoadSceneWithLoading(string sceneName)
        {
            if (isLoading) return;
            targetScene = sceneName;
            StartCoroutine(LoadSceneCoroutine());
        }

        private IEnumerator LoadSceneCoroutine()
        {
            isLoading = true;

            // 로딩 씬으로 전환
            AsyncOperation loadLoading = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(loadingScene);
            while (!loadLoading.isDone)
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.5f); // 로딩 화면 표시 시간

            // 실제 씬 로드
            AsyncOperation loadTarget = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(targetScene);
            loadTarget.allowSceneActivation = false;

            while (loadTarget.progress < 0.9f)
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.5f);

            loadTarget.allowSceneActivation = true;
            isLoading = false;
        }

        public void LoadMainMenu()
        {
            LoadSceneWithLoading(mainMenuScene);
        }

        public void LoadGame()
        {
            LoadSceneWithLoading(gameScene);
        }
    }
}

