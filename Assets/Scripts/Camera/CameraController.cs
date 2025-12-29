using UnityEngine;

namespace StackAndBreak
{
    /// <summary>
    /// 카메라 컨트롤러 - 로컬 플레이어 추적 및 관찰 모드
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private float followSpeed = 5f;
        [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);
        [SerializeField] private bool smoothFollow = true;

        private Transform target;
        private Transform observeTarget;
        private bool isObserving = false;

        private void LateUpdate()
        {
            if (isObserving && observeTarget != null)
            {
                // 관찰 모드: 다른 플레이어 추적
                FollowTarget(observeTarget);
            }
            else if (target != null)
            {
                // 일반 모드: 로컬 플레이어 추적
                FollowTarget(target);
            }
        }

        private void FollowTarget(Transform targetTransform)
        {
            if (targetTransform == null) return;

            Vector3 targetPosition = targetTransform.position + offset;

            if (smoothFollow)
            {
                transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);
            }
            else
            {
                transform.position = targetPosition;
            }
        }

        /// <summary>
        /// 추적 대상 설정 (로컬 플레이어)
        /// </summary>
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            isObserving = false;
            observeTarget = null;
        }

        /// <summary>
        /// 관찰 대상 설정 (다른 플레이어)
        /// </summary>
        public void SetObserveTarget(Transform observeTarget)
        {
            this.observeTarget = observeTarget;
            isObserving = true;
        }

        /// <summary>
        /// 관찰 모드 종료
        /// </summary>
        public void StopObserving()
        {
            isObserving = false;
            observeTarget = null;
        }

        /// <summary>
        /// 로컬 플레이어 찾아서 자동 설정
        /// </summary>
        public void FindAndSetLocalPlayer()
        {
            Player.PlayerController[] players = FindObjectsOfType<Player.PlayerController>();
            foreach (var player in players)
            {
                if (player.IsLocalPlayer)
                {
                    SetTarget(player.transform);
                    break;
                }
            }
        }
    }
}

