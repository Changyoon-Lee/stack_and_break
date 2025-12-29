using System;
using System.Text;
using UnityEngine;
using StackAndBreak.Network;

namespace StackAndBreak.Network
{
    public class MessageHandler : MonoBehaviour
    {
        private NetworkClient networkClient;
        private byte[] buffer = new byte[4096];

        private void Awake()
        {
            networkClient = GetComponent<NetworkClient>();
        }

        private void Update()
        {
            if (networkClient != null && networkClient.IsConnected)
            {
                ReceiveMessages();
            }
        }

        private void ReceiveMessages()
        {
            // 메시지 수신 로직
            // 실제 구현은 네트워크 라이브러리에 따라 다를 수 있음
        }

        public void HandleMessage(string message)
        {
            // 메시지 파싱 및 처리
            Debug.Log($"Received message: {message}");
        }
    }
}

