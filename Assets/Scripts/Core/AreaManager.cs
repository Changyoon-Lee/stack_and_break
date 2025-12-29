using System.Collections.Generic;
using UnityEngine;
using StackAndBreak.Player;

namespace StackAndBreak.Core
{
    /// <summary>
    /// 지역 관리 시스템 - 파밍 지역과 보스 지역 관리
    /// </summary>
    public class AreaManager : MonoBehaviour
    {
        public static AreaManager Instance { get; private set; }

        [Header("Area Settings")]
        [SerializeField] private int columns = 3;
        [SerializeField] private int rows = 2;
        [SerializeField] private float areaWidth = 10f;
        [SerializeField] private float areaHeight = 10f;
        [SerializeField] private float areaSpacing = 2f;
        [SerializeField] private Color areaBorderColor = Color.white;
        [SerializeField] private float borderThickness = 0.1f;

        [Header("Boss Area Settings")]
        [SerializeField] private float bossAreaWidth = 20f;
        [SerializeField] private float bossAreaHeight = 15f;
        [SerializeField] private Vector2 bossAreaCenter = Vector2.zero;

        private Dictionary<string, FarmingArea> playerAreas = new Dictionary<string, FarmingArea>();
        private BossArea bossArea;
        private int maxPlayers = 6; // 3x2 = 6명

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

        private void Start()
        {
            InitializeAreas();
        }

        /// <summary>
        /// 지역 초기화
        /// </summary>
        private void InitializeAreas()
        {
            // 파밍 지역 생성 (3x2 그리드)
            CreateFarmingAreas();
            
            // 보스 지역 생성
            CreateBossArea();
        }

        /// <summary>
        /// 파밍 지역 생성 (3x2 그리드)
        /// </summary>
        private void CreateFarmingAreas()
        {
            float startX = -(columns - 1) * (areaWidth + areaSpacing) / 2f;
            float startY = (rows - 1) * (areaHeight + areaSpacing) / 2f;

            int areaIndex = 0;
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    float x = startX + col * (areaWidth + areaSpacing);
                    float y = startY - row * (areaHeight + areaSpacing);

                    Vector2 center = new Vector2(x, y);
                    FarmingArea area = CreateFarmingArea(areaIndex, center);
                    playerAreas[$"Player_{areaIndex}"] = area;
                    areaIndex++;
                }
            }
        }

        /// <summary>
        /// 개별 파밍 지역 생성
        /// </summary>
        private FarmingArea CreateFarmingArea(int index, Vector2 center)
        {
            GameObject areaObj = new GameObject($"FarmingArea_{index}");
            areaObj.transform.SetParent(transform);
            
            FarmingArea area = areaObj.AddComponent<FarmingArea>();
            area.Initialize(center, areaWidth, areaHeight, areaBorderColor, borderThickness);

            return area;
        }

        /// <summary>
        /// 보스 지역 생성
        /// </summary>
        private void CreateBossArea()
        {
            GameObject bossAreaObj = new GameObject("BossArea");
            bossAreaObj.transform.SetParent(transform);
            
            bossArea = bossAreaObj.AddComponent<BossArea>();
            bossArea.Initialize(bossAreaCenter, bossAreaWidth, bossAreaHeight, areaBorderColor, borderThickness);
        }

        /// <summary>
        /// 플레이어를 파밍 지역에 할당
        /// </summary>
        public void AssignPlayerToArea(string playerId, int areaIndex)
        {
            if (areaIndex < 0 || areaIndex >= maxPlayers)
            {
                Debug.LogWarning($"Invalid area index: {areaIndex}");
                return;
            }

            string areaKey = $"Player_{areaIndex}";
            if (playerAreas.ContainsKey(areaKey))
            {
                FarmingArea area = playerAreas[areaKey];
                area.AssignPlayer(playerId);
                
                // 플레이어를 지역 중심으로 이동
                PlayerController player = FindPlayerById(playerId);
                if (player != null)
                {
                    player.transform.position = area.Center;
                }
            }
        }

        /// <summary>
        /// 모든 플레이어를 보스 지역으로 이동
        /// </summary>
        public void MoveAllPlayersToBossArea()
        {
            if (bossArea == null) return;

            PlayerController[] players = FindObjectsOfType<PlayerController>();
            foreach (var player in players)
            {
                if (player.IsLocalPlayer)
                {
                    player.transform.position = bossArea.Center;
                }
            }
        }

        /// <summary>
        /// 플레이어를 자신의 파밍 지역으로 이동
        /// </summary>
        public void MovePlayerToFarmingArea(string playerId)
        {
            FarmingArea area = GetPlayerArea(playerId);
            if (area != null)
            {
                PlayerController player = FindPlayerById(playerId);
                if (player != null)
                {
                    player.transform.position = area.Center;
                }
            }
        }

        /// <summary>
        /// 플레이어의 파밍 지역 가져오기
        /// </summary>
        public FarmingArea GetPlayerArea(string playerId)
        {
            foreach (var area in playerAreas.Values)
            {
                if (area.AssignedPlayerId == playerId)
                {
                    return area;
                }
            }
            return null;
        }

        /// <summary>
        /// 보스 지역 가져오기
        /// </summary>
        public BossArea GetBossArea()
        {
            return bossArea;
        }

        private PlayerController FindPlayerById(string playerId)
        {
            PlayerController[] players = FindObjectsOfType<PlayerController>();
            foreach (var player in players)
            {
                // TODO: PlayerController에 playerId 필드 추가 필요
                if (player.name.Contains(playerId))
                {
                    return player;
                }
            }
            return null;
        }
    }
}


