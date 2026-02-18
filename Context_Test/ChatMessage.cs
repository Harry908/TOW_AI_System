using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

namespace Assets.Scripts.Context_Test
{
    public class ChatMessage : MonoBehaviour
    {
        [SerializeField] TMP_Text messageText;

        public void SetText(string message, ChatPanel.MessageType type, DateTime timestamp)
        {
            string timeStr = timestamp.ToString("HH:mm");
            string formatted = $"[{timeStr}] {message}";

            messageText.text = formatted;

            // Optional: color by type
            switch (type)
            {
                case ChatPanel.MessageType.Player:
                    messageText.color = Color.cyan;
                    break;
                case ChatPanel.MessageType.NPC:
                    messageText.color = Color.yellow;
                    break;
                case ChatPanel.MessageType.System:
                    messageText.color = Color.gray;
                    break;
                case ChatPanel.MessageType.Error:
                    messageText.color = Color.red;
                    break;
            }
        }
    }
}