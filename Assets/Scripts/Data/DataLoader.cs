using System;
using System.IO;
using UnityEngine;

namespace StackAndBreak.Data
{
    public static class DataLoader
    {
        /// <summary>
        /// StreamingAssets 폴더에서 JSON 파일을 로드합니다.
        /// </summary>
        /// <typeparam name="T">로드할 데이터 타입</typeparam>
        /// <param name="fileName">파일 이름 (예: "data/boss.json")</param>
        /// <returns>로드된 데이터 객체</returns>
        public static T LoadJson<T>(string fileName)
        {
            string filePath = Path.Combine(Application.streamingAssetsPath, fileName);

            if (!File.Exists(filePath))
            {
                Debug.LogError($"File not found: {filePath}");
                return default(T);
            }

            try
            {
                string jsonContent = File.ReadAllText(filePath);
                T data = JsonUtility.FromJson<T>(jsonContent);
                return data;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load JSON file {filePath}: {e.Message}");
                return default(T);
            }
        }

        /// <summary>
        /// JSON 파일을 문자열로 로드합니다.
        /// </summary>
        public static string LoadJsonString(string fileName)
        {
            string filePath = Path.Combine(Application.streamingAssetsPath, fileName);

            if (!File.Exists(filePath))
            {
                Debug.LogError($"File not found: {filePath}");
                return null;
            }

            try
            {
                return File.ReadAllText(filePath);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load JSON file {filePath}: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// JSON 문자열을 객체로 변환합니다.
        /// </summary>
        public static T FromJson<T>(string json)
        {
            try
            {
                return JsonUtility.FromJson<T>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to parse JSON: {e.Message}");
                return default(T);
            }
        }
    }
}

