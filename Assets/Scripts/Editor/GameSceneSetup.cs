using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using StackAndBreak.Core;
using StackAndBreak.Data;
using StackAndBreak.Player;
using StackAndBreak.Box;
using StackAndBreak.Combat;
using StackAndBreak.Rewards;
using StackAndBreak.Pets;
using StackAndBreak.Inventory;
using StackAndBreak.Cards;
using StackAndBreak.Weapons;

namespace StackAndBreak.Editor
{
    /// <summary>
    /// 게임 씬 자동 설정 에디터 스크립트
    /// </summary>
    public class GameSceneSetup : EditorWindow
    {
        [MenuItem("StackAndBreak/Setup Game Scene")]
        public static void SetupGameScene()
        {
            // Main 씬 열기
            Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
            
            // 씬 초기화
            ClearScene();
            
            // 기본 오브젝트 생성
            CreateCamera();
            CreateManagers();
            CreatePlayer();
            CreateBoxes();
            CreateUI();
            
            // 씬 저장
            EditorSceneManager.SaveScene(scene);
            
            Debug.Log("게임 씬 설정이 완료되었습니다!");
        }

        private static void ClearScene()
        {
            // 기존 오브젝트 제거 (Main Camera, Directional Light 제외)
            GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
            foreach (GameObject obj in allObjects)
            {
                if (obj.name != "Main Camera" && obj.name != "Directional Light")
                {
                    Object.DestroyImmediate(obj);
                }
            }
        }

        private static void CreateCamera()
        {
            // Main Camera 찾기 또는 생성
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject cameraObj = new GameObject("Main Camera");
                mainCamera = cameraObj.AddComponent<Camera>();
                cameraObj.tag = "MainCamera";
            }

            // CameraController 추가
            if (mainCamera.GetComponent<StackAndBreak.CameraController>() == null)
            {
                mainCamera.gameObject.AddComponent<StackAndBreak.CameraController>();
            }

            // 2D 카메라 설정
            mainCamera.orthographic = true;
            mainCamera.orthographicSize = 5f;
            mainCamera.transform.position = new Vector3(0, 0, -10);
        }

        private static void CreateManagers()
        {
            // GameManager
            CreateManager<GameManager>("GameManager");
            
            // DataManager
            CreateManager<DataManager>("DataManager");
            
            // TickSystem
            CreateManager<TickSystem>("TickSystem");
            
            // DamageSystem
            CreateManager<DamageSystem>("DamageSystem");
            
            // DotTickSystem
            CreateManager<DotTickSystem>("DotTickSystem");
            
            // RewardManager
            CreateManager<RewardManager>("RewardManager");
            
            // PetManager
            CreateManager<PetManager>("PetManager");
            
            // PetInventory
            CreateManager<PetInventory>("PetInventory");
            
            // InventoryManager
            CreateManager<InventoryManager>("InventoryManager");
            
            // AreaManager
            CreateManager<AreaManager>("AreaManager");
            
            // PlayerCardManager
            CreateManager<PlayerCardManager>("PlayerCardManager");
            
            // CardEffectApplier
            CreateManager<CardEffectApplier>("CardEffectApplier");
            
            // CardSelectionSystem
            CreateManager<CardSelectionSystem>("CardSelectionSystem");
        }

        private static void CreateManager<T>(string name) where T : MonoBehaviour
        {
            if (Object.FindObjectOfType<T>() == null)
            {
                GameObject obj = new GameObject(name);
                obj.AddComponent<T>();
            }
        }

        private static void CreatePlayer()
        {
            // Player 프리팹 로드
            GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Player.prefab");
            if (playerPrefab != null)
            {
                GameObject player = PrefabUtility.InstantiatePrefab(playerPrefab) as GameObject;
                player.name = "Player";
                player.transform.position = Vector3.zero;
                
                // 로컬 플레이어로 설정
                PlayerController controller = player.GetComponent<PlayerController>();
                if (controller != null)
                {
                    // IsLocalPlayer 설정 (필요시)
                }
            }
            else
            {
                Debug.LogWarning("Player 프리팹을 찾을 수 없습니다. Prefabs/Player/Player.prefab 경로를 확인하세요.");
            }
        }

        private static void CreateBoxes()
        {
            // BoxSpawner 생성
            GameObject spawnerObj = new GameObject("BoxSpawner");
            BoxSpawner spawner = spawnerObj.AddComponent<BoxSpawner>();
            
            // Box 프리팹 로드
            GameObject boxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Box/Box.prefab");
            if (boxPrefab != null)
            {
                // 테스트용으로 상자 몇 개 배치
                for (int i = 0; i < 5; i++)
                {
                    GameObject box = PrefabUtility.InstantiatePrefab(boxPrefab) as GameObject;
                    box.name = $"Box_{i}";
                    box.transform.position = new Vector3(i * 2f, 0, 0);
                }
            }
        }

        private static void CreateUI()
        {
            // Canvas 생성
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            // KeyUI
            GameObject keyUIObj = new GameObject("KeyUI");
            keyUIObj.transform.SetParent(canvasObj.transform, false);
            keyUIObj.AddComponent<StackAndBreak.UI.KeyUI>();

            // InventoryUI (나중에 UI 요소 추가)
            GameObject inventoryUIObj = new GameObject("InventoryUI");
            inventoryUIObj.transform.SetParent(canvasObj.transform, false);
            inventoryUIObj.AddComponent<StackAndBreak.UI.InventoryUI>();

            // PlayerInfoUI
            GameObject playerInfoUIObj = new GameObject("PlayerInfoUI");
            playerInfoUIObj.transform.SetParent(canvasObj.transform, false);
            playerInfoUIObj.AddComponent<StackAndBreak.UI.PlayerInfoUI>();

            // CardSelectionUI
            GameObject cardSelectionUIObj = new GameObject("CardSelectionUI");
            cardSelectionUIObj.transform.SetParent(canvasObj.transform, false);
            cardSelectionUIObj.AddComponent<StackAndBreak.UI.CardSelectionUI>();
        }
    }
}

