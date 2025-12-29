using System;
using UnityEngine;
using System.Net.Sockets;
using System.Text;

namespace StackAndBreak.Network
{
    public class NetworkClient : MonoBehaviour
    {
        public static NetworkClient Instance { get; private set; }

        [Header("Network Settings")]
        [SerializeField] private string serverAddress = "localhost";
        [SerializeField] private int serverPort = 7777;

        private TcpClient tcpClient;
        private NetworkStream stream;
        private MessageHandler messageHandler;
        private bool isConnected = false;

        public bool IsConnected => isConnected;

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

            messageHandler = GetComponent<MessageHandler>();
            if (messageHandler == null)
            {
                messageHandler = gameObject.AddComponent<MessageHandler>();
            }
        }

        private void Start()
        {
            LoadConfig();
        }

        private void LoadConfig()
        {
            string configPath = System.IO.Path.Combine(Application.streamingAssetsPath, "config.json");
            if (System.IO.File.Exists(configPath))
            {
                string json = System.IO.File.ReadAllText(configPath);
                ConfigData config = JsonUtility.FromJson<ConfigData>(json);
                
                if (config != null)
                {
                    serverAddress = config.serverAddress;
                    serverPort = config.serverPort;
                }
            }
        }

        public void Connect()
        {
            try
            {
                tcpClient = new TcpClient();
                tcpClient.Connect(serverAddress, serverPort);
                stream = tcpClient.GetStream();
                isConnected = true;

                Debug.Log($"Connected to server: {serverAddress}:{serverPort}");
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to connect: {e.Message}");
                isConnected = false;
            }
        }

        public void Disconnect()
        {
            if (stream != null)
            {
                stream.Close();
            }
            if (tcpClient != null)
            {
                tcpClient.Close();
            }
            isConnected = false;
        }

        public new void SendMessage(string message)
        {
            if (!isConnected || stream == null) return;

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message);
                stream.Write(data, 0, data.Length);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to send message: {e.Message}");
            }
        }

        private void OnDestroy()
        {
            Disconnect();
        }
    }

    [System.Serializable]
    public class ConfigData
    {
        public string serverAddress;
        public int serverPort;
    }
}

