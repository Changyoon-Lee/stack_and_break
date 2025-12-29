using System.Collections.Generic;
using UnityEngine;
using StackAndBreak.Entities.Box;
using StackAndBreak.Data;

namespace StackAndBreak.Box
{
    /// <summary>
    /// 상자 스포너 - 고정 위치에 상자 생성 및 관리
    /// </summary>
    public class BoxSpawner : MonoBehaviour
    {
        public static BoxSpawner Instance { get; private set; }

        [Header("Spawn Settings")]
        [SerializeField] private GameObject boxPrefab;
        [SerializeField] private List<Transform> spawnPoints = new List<Transform>();
        [SerializeField] private int boxesPerPlayer = 1; // 플레이어당 상자 개수

        private List<BoxController> spawnedBoxes = new List<BoxController>();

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
            // 데이터 로드 대기
            if (DataManager.Instance != null)
            {
                if (DataManager.Instance.IsDataLoaded)
                {
                    SpawnAllBoxes();
                }
                else
                {
                    DataManager.Instance.OnDataLoaded += SpawnAllBoxes;
                }
            }
        }

        /// <summary>
        /// 모든 상자 스폰
        /// </summary>
        private void SpawnAllBoxes()
        {
            if (boxPrefab == null)
            {
                Debug.LogError("Box prefab is not assigned!");
                return;
            }

            // 스폰 포인트가 없으면 자동 생성
            if (spawnPoints.Count == 0)
            {
                CreateDefaultSpawnPoints();
            }

            // 각 스폰 포인트에 상자 생성
            foreach (var spawnPoint in spawnPoints)
            {
                SpawnBox(spawnPoint.position);
            }
        }

        /// <summary>
        /// 기본 스폰 포인트 생성
        /// </summary>
        private void CreateDefaultSpawnPoints()
        {
            // 예시: 그리드 형태로 스폰 포인트 생성
            int gridSize = 5;
            float spacing = 3f;

            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    Vector3 position = new Vector3(
                        (x - gridSize / 2) * spacing,
                        (y - gridSize / 2) * spacing,
                        0
                    );

                    GameObject spawnPoint = new GameObject($"SpawnPoint_{x}_{y}");
                    spawnPoint.transform.position = position;
                    spawnPoint.transform.SetParent(transform);
                    spawnPoints.Add(spawnPoint.transform);
                }
            }
        }

        /// <summary>
        /// 특정 위치에 상자 스폰
        /// </summary>
        public BoxController SpawnBox(Vector2 position, int level = 1)
        {
            if (boxPrefab == null) return null;

            GameObject boxObj = Instantiate(boxPrefab, position, Quaternion.identity);
            BoxController box = boxObj.GetComponent<BoxController>();

            if (box != null)
            {
                box.InitializeBox(level);
                box.OnBoxBroken += HandleBoxBroken;
                box.OnBoxRespawned += HandleBoxRespawned;
                spawnedBoxes.Add(box);
            }

            return box;
        }

        /// <summary>
        /// 상자 파괴 처리
        /// </summary>
        private void HandleBoxBroken(BoxController box, BoxReward reward)
        {
            Debug.Log($"Box {box.BoxId} broken! Level: {box.BoxLevel}");
            // 상자는 자동으로 리스폰됨
        }

        /// <summary>
        /// 상자 리스폰 처리
        /// </summary>
        private void HandleBoxRespawned(BoxController box)
        {
            Debug.Log($"Box {box.BoxId} respawned! New Level: {box.BoxLevel}");
        }

        /// <summary>
        /// 모든 상자 제거
        /// </summary>
        public void ClearAllBoxes()
        {
            foreach (var box in spawnedBoxes)
            {
                if (box != null)
                {
                    box.OnBoxBroken -= HandleBoxBroken;
                    box.OnBoxRespawned -= HandleBoxRespawned;
                    Destroy(box.gameObject);
                }
            }
            spawnedBoxes.Clear();
        }

        /// <summary>
        /// 스폰 포인트 추가
        /// </summary>
        public void AddSpawnPoint(Transform spawnPoint)
        {
            if (!spawnPoints.Contains(spawnPoint))
            {
                spawnPoints.Add(spawnPoint);
            }
        }

        public List<BoxController> GetSpawnedBoxes()
        {
            return new List<BoxController>(spawnedBoxes);
        }
    }
}

