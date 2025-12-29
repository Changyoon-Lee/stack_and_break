using UnityEngine;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 기본 UI 패널 클래스
    /// </summary>
    public class UIPanel : MonoBehaviour
    {
        [Header("Panel Settings")]
        [SerializeField] protected bool startVisible = false;
        [SerializeField] protected bool pauseGameWhenVisible = false;

        private CanvasGroup canvasGroup;
        private bool isVisible = false;

        public bool IsVisible => isVisible;

        protected virtual void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            if (startVisible)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }

        /// <summary>
        /// 패널 표시
        /// </summary>
        public virtual void Show()
        {
            isVisible = true;
            gameObject.SetActive(true);

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            }

            if (pauseGameWhenVisible)
            {
                Time.timeScale = 0f;
            }

            OnShow();
        }

        /// <summary>
        /// 패널 숨김
        /// </summary>
        public virtual void Hide()
        {
            isVisible = false;

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }

            if (pauseGameWhenVisible)
            {
                Time.timeScale = 1f;
            }

            OnHide();
        }

        /// <summary>
        /// 패널 토글
        /// </summary>
        public virtual void Toggle()
        {
            if (isVisible)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        protected virtual void OnShow() { }
        protected virtual void OnHide() { }
    }
}

