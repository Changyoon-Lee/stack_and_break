using UnityEngine;
using StackAndBreak.Entities.Box;
using StackAndBreak.Core;

namespace StackAndBreak.Box
{
    /// <summary>
    /// 상자 HP 재생을 TickSystem과 연동
    /// </summary>
    public class BoxTickHandler : MonoBehaviour
    {
        private BoxController boxController;

        private void Awake()
        {
            boxController = GetComponent<BoxController>();
        }

        private void Start()
        {
            if (TickSystem.Instance != null)
            {
                TickSystem.Instance.OnTick += OnTick;
            }
        }

        private void OnDestroy()
        {
            if (TickSystem.Instance != null)
            {
                TickSystem.Instance.OnTick -= OnTick;
            }
        }

        private void OnTick()
        {
            // BoxController는 이미 Update에서 재생을 처리하므로 여기서는 불필요
            // 필요시 추가 로직 구현
        }
    }
}

