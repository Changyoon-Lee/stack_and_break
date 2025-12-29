using System;
using UnityEngine;

namespace StackAndBreak.Core
{
    public class TickSystem : MonoBehaviour
    {
        public static TickSystem Instance { get; private set; }

        public event Action OnTick;

        [SerializeField] private float tickInterval = 1f;
        private float tickTimer;

        public float TickInterval => tickInterval;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            tickTimer += Time.deltaTime;
            
            if (tickTimer >= tickInterval)
            {
                tickTimer = 0f;
                OnTick?.Invoke();
            }
        }

        public void SetTickInterval(float interval)
        {
            tickInterval = Mathf.Max(0.1f, interval);
        }
    }
}

