using UnityEngine;
using UnityEngine.UI;
using StackAndBreak.Player;
using System.Collections;

namespace StackAndBreak.UI
{
    /// <summary>
    /// 열쇠 UI - 상자 레벨, 열쇠 개수 표시
    /// </summary>
    public class KeyUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text boxLevelText;
        [SerializeField] private Text keyCountText;
        [SerializeField] private Image keyIcon;
        [SerializeField] private RectTransform keyIconRect;
        [SerializeField] private GameObject keyCollectEffect;

        private PlayerStats playerStats;
        private int lastKeyCount = 0;
        private int lastBoxLevel = 1;

        private void Start()
        {
            // 플레이어 스탯 찾기
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                playerStats = player.Stats;
            }

            UpdateUI();
        }

        private void Update()
        {
            if (playerStats != null)
            {
                // 열쇠 개수 변경 감지
                if (playerStats.Keys != lastKeyCount)
                {
                    OnKeyCountChanged();
                    lastKeyCount = playerStats.Keys;
                }

                // 상자 레벨 변경 감지
                if (playerStats.BoxLevel != lastBoxLevel)
                {
                    OnBoxLevelChanged();
                    lastBoxLevel = playerStats.BoxLevel;
                }
            }
        }

        /// <summary>
        /// UI 업데이트
        /// </summary>
        public void UpdateUI()
        {
            if (playerStats == null) return;

            // 상자 레벨 표시
            if (boxLevelText != null)
            {
                boxLevelText.text = $"상자 레벨: {playerStats.BoxLevel}";
            }

            // 열쇠 개수 표시
            if (keyCountText != null)
            {
                keyCountText.text = $"{playerStats.Keys} / 5";
            }
        }

        /// <summary>
        /// 열쇠 개수 변경 시 애니메이션
        /// </summary>
        private void OnKeyCountChanged()
        {
            UpdateUI();

            // 키 아이콘 애니메이션
            if (keyIconRect != null)
            {
                StartCoroutine(PunchScaleAnimation(keyIconRect, 0.3f));
            }

            // 수집 이펙트
            if (keyCollectEffect != null)
            {
                GameObject effect = Instantiate(keyCollectEffect, keyIconRect.position, Quaternion.identity, transform);
                Destroy(effect, 2f);
            }
        }

        /// <summary>
        /// 상자 레벨 변경 시 애니메이션
        /// </summary>
        private void OnBoxLevelChanged()
        {
            UpdateUI();

            // 레벨업 애니메이션
            if (boxLevelText != null)
            {
                StartCoroutine(PunchScaleAnimation(boxLevelText.transform, 0.5f));
            }
        }

        /// <summary>
        /// 열쇠 수집 애니메이션 (상자에서 UI로 이동)
        /// </summary>
        public void PlayKeyCollectAnimation(Vector2 worldPosition)
        {
            if (keyIconRect == null) return;

            // 월드 좌표를 UI 좌표로 변환
            Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPosition);
            Vector2 uiPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                transform as RectTransform, screenPos, null, out uiPos);

            // 임시 키 아이콘 생성
            GameObject tempKey = new GameObject("TempKey");
            RectTransform tempRect = tempKey.AddComponent<RectTransform>();
            Image tempImage = tempKey.AddComponent<Image>();
            tempImage.sprite = keyIcon.sprite;
            tempRect.SetParent(transform, false);
            tempRect.position = screenPos;
            tempRect.sizeDelta = keyIconRect.sizeDelta;

            // UI 위치로 이동
            StartCoroutine(MoveToUI(tempRect, keyIconRect.position, 0.5f, () =>
            {
                OnKeyCountChanged();
                Destroy(tempKey);
            }));
        }

        private IEnumerator PunchScaleAnimation(Transform target, float duration)
        {
            Vector3 originalScale = target.localScale;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float scale = 1f + Mathf.Sin(t * Mathf.PI) * 0.3f;
                target.localScale = originalScale * scale;
                yield return null;
            }

            target.localScale = originalScale;
        }

        private IEnumerator MoveToUI(RectTransform target, Vector2 targetPosition, float duration, System.Action onComplete)
        {
            Vector2 startPosition = target.position;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                // Ease In Back 커브
                t = 1f - Mathf.Pow(1f - t, 3f);
                target.position = Vector2.Lerp(startPosition, targetPosition, t);
                yield return null;
            }

            target.position = targetPosition;
            onComplete?.Invoke();
        }
    }
}

