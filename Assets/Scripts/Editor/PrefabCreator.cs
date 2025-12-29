using UnityEngine;
using UnityEditor;
using StackAndBreak.Player;
using StackAndBreak.Entities.Box;
using StackAndBreak.Pets;
using StackAndBreak.Rewards;
using StackAndBreak.Weapons;
using StackAndBreak.Cards;
using StackAndBreak.Box;

namespace StackAndBreak.Editor
{
    /// <summary>
    /// 프리팹 자동 생성 에디터 스크립트
    /// </summary>
    public class PrefabCreator : EditorWindow
    {
        [MenuItem("StackAndBreak/Create All Prefabs")]
        public static void CreateAllPrefabs()
        {
            CreatePlayerPrefab();
            CreateBoxPrefab();
            CreatePetPrefab();
            CreateRewardDropPrefab();
            
            Debug.Log("모든 프리팹이 생성되었습니다!");
        }

        [MenuItem("StackAndBreak/Create Player Prefab")]
        public static void CreatePlayerPrefab()
        {
            // GameObject 생성
            GameObject playerObj = new GameObject("Player");
            
            // 컴포넌트 추가
            SpriteRenderer spriteRenderer = playerObj.AddComponent<SpriteRenderer>();
            CircleCollider2D collider = playerObj.AddComponent<CircleCollider2D>();
            Rigidbody2D rb = playerObj.AddComponent<Rigidbody2D>();
            PlayerController playerController = playerObj.AddComponent<PlayerController>();
            PlayerStats playerStats = playerObj.AddComponent<PlayerStats>();
            AutoAttack autoAttack = playerObj.AddComponent<AutoAttack>();
            WeaponController weaponController = playerObj.AddComponent<WeaponController>();
            PlayerCardManager cardManager = playerObj.AddComponent<PlayerCardManager>();

            // Rigidbody2D 설정
            rb.gravityScale = 0f;
            rb.drag = 5f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            // Collider 설정
            collider.radius = 0.5f;

            // SpriteRenderer 설정
            spriteRenderer.sortingOrder = 1;

            // 프리팹 저장
            string path = "Assets/Prefabs/Player/Player.prefab";
            EnsureDirectoryExists("Assets/Prefabs/Player");
            PrefabUtility.SaveAsPrefabAsset(playerObj, path);
            DestroyImmediate(playerObj);
            
            Debug.Log($"Player 프리팹 생성 완료: {path}");
        }

        [MenuItem("StackAndBreak/Create Box Prefab")]
        public static void CreateBoxPrefab()
        {
            GameObject boxObj = new GameObject("Box");
            
            SpriteRenderer spriteRenderer = boxObj.AddComponent<SpriteRenderer>();
            BoxCollider2D collider = boxObj.AddComponent<BoxCollider2D>();
            BoxController boxController = boxObj.AddComponent<BoxController>();
            BoxTickHandler tickHandler = boxObj.AddComponent<BoxTickHandler>();

            spriteRenderer.sortingOrder = 0;

            string path = "Assets/Prefabs/Box/Box.prefab";
            EnsureDirectoryExists("Assets/Prefabs/Box");
            PrefabUtility.SaveAsPrefabAsset(boxObj, path);
            DestroyImmediate(boxObj);
            
            Debug.Log($"Box 프리팹 생성 완료: {path}");
        }

        [MenuItem("StackAndBreak/Create Pet Prefab")]
        public static void CreatePetPrefab()
        {
            GameObject petObj = new GameObject("Pet");
            
            SpriteRenderer spriteRenderer = petObj.AddComponent<SpriteRenderer>();
            CircleCollider2D collider = petObj.AddComponent<CircleCollider2D>();
            PetController petController = petObj.AddComponent<PetController>();

            collider.radius = 0.5f;
            spriteRenderer.sortingOrder = 1;

            string path = "Assets/Prefabs/Pet/Pet.prefab";
            EnsureDirectoryExists("Assets/Prefabs/Pet");
            PrefabUtility.SaveAsPrefabAsset(petObj, path);
            DestroyImmediate(petObj);
            
            Debug.Log($"Pet 프리팹 생성 완료: {path}");
        }

        [MenuItem("StackAndBreak/Create RewardDrop Prefab")]
        public static void CreateRewardDropPrefab()
        {
            GameObject rewardObj = new GameObject("RewardDrop");
            
            SpriteRenderer spriteRenderer = rewardObj.AddComponent<SpriteRenderer>();
            CircleCollider2D collider = rewardObj.AddComponent<CircleCollider2D>();
            Rigidbody2D rb = rewardObj.AddComponent<Rigidbody2D>();
            RewardDrop rewardDrop = rewardObj.AddComponent<RewardDrop>();

            collider.isTrigger = true;
            collider.radius = 0.3f;
            rb.gravityScale = 0.5f;
            rb.drag = 2f;
            spriteRenderer.sortingOrder = 2;

            string path = "Assets/Prefabs/Rewards/RewardDrop.prefab";
            EnsureDirectoryExists("Assets/Prefabs/Rewards");
            PrefabUtility.SaveAsPrefabAsset(rewardObj, path);
            DestroyImmediate(rewardObj);
            
            Debug.Log($"RewardDrop 프리팹 생성 완료: {path}");
        }

        private static void EnsureDirectoryExists(string path)
        {
            string directory = System.IO.Path.GetDirectoryName(path);
            if (!AssetDatabase.IsValidFolder(directory))
            {
                string parentDir = System.IO.Path.GetDirectoryName(directory);
                string folderName = System.IO.Path.GetFileName(directory);
                AssetDatabase.CreateFolder(parentDir, folderName);
            }
        }
    }
}

