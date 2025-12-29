using System;
using UnityEngine;
using StackAndBreak.Player;

namespace StackAndBreak.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Settings")]
        [SerializeField] private float farmingTimeDuration = 300f; // 5분
        [SerializeField] private int currentBossIndex = 0;
        [SerializeField] private int maxBossCount = 4;

        private GameState currentState = GameState.Waiting;
        private float stateTimer = 0f;
        private bool isGameRunning = false;

        // 게임 상태 변경 이벤트
        public event Action<GameState> OnStateChanged;
        public event Action<float> OnFarmingTimeUpdated; // 남은 시간
        public event Action<int> OnBossChanged; // 보스 인덱스

        public GameState CurrentState => currentState;
        public float StateTimer => stateTimer;
        public int CurrentBossIndex => currentBossIndex;
        public bool IsGameRunning => isGameRunning;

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

        private void Start()
        {
            InitializeGame();
        }

        private void Update()
        {
            if (!isGameRunning) return;

            stateTimer -= Time.deltaTime;

            switch (currentState)
            {
                case GameState.Farming:
                    OnFarmingTimeUpdated?.Invoke(stateTimer);
                    if (stateTimer <= 0f)
                    {
                        TransitionToBoss();
                    }
                    break;

                case GameState.Boss:
                    // 보스 전투는 서버에서 관리하거나 별도 타이머 필요
                    break;
            }
        }

        private void InitializeGame()
        {
            ChangeState(GameState.Waiting);
        }

        public void StartGame()
        {
            isGameRunning = true;
            currentBossIndex = 0;
            StartFarmingPhase();
        }

        public void StartFarmingPhase()
        {
            stateTimer = farmingTimeDuration;
            ChangeState(GameState.Farming);
            
            // 모든 플레이어를 자신의 파밍 지역으로 이동
            if (AreaManager.Instance != null)
            {
                PlayerController[] players = FindObjectsOfType<PlayerController>();
                foreach (var player in players)
                {
                    if (player.IsLocalPlayer)
                    {
                        AreaManager.Instance.MovePlayerToFarmingArea(player.PlayerId);
                    }
                }
            }
        }

        public void TransitionToBoss()
        {
            if (currentBossIndex >= maxBossCount)
            {
                // 모든 보스 클리어
                ChangeState(GameState.Waiting);
                isGameRunning = false;
                return;
            }

            currentBossIndex++;
            ChangeState(GameState.Boss);
            OnBossChanged?.Invoke(currentBossIndex);
            
            // 모든 플레이어를 보스 지역으로 이동
            if (AreaManager.Instance != null)
            {
                AreaManager.Instance.MoveAllPlayersToBossArea();
            }
        }

        public void OnBossDefeated()
        {
            if (currentBossIndex >= maxBossCount)
            {
                // 모든 보스 클리어
                ChangeState(GameState.Waiting);
                isGameRunning = false;
            }
            else
            {
                StartFarmingPhase();
            }
        }

        public void ChangeState(GameState newState)
        {
            if (currentState == newState) return;

            GameState previousState = currentState;
            currentState = newState;
            stateTimer = 0f;

            Debug.Log($"Game State Changed: {previousState} -> {newState}");
            OnStateChanged?.Invoke(newState);
        }

        public void PauseGame()
        {
            Time.timeScale = 0f;
        }

        public void ResumeGame()
        {
            Time.timeScale = 1f;
        }
    }
}
