using UnityEngine;

/// <summary>
/// Links AI orchestrator with the multiplayer chat manager (so messages between AI and player can be seen in the chat)
/// </summary>
public class AIMessageManager : MonoBehaviour
{
    public AI_Orchestrator orchestrator;
    public ChatPanel chatManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Subscribe AI events to chat manager
        orchestrator.OnSTTCompleted += (spokenInput) => chatManager.SendChatMessage(spokenInput, "You", ChatPanel.MessageType.Player);
        orchestrator.OnLLMCompleted += (response) => chatManager.SendChatMessage(response, "Sommelier", ChatPanel.MessageType.NPC);
        chatManager.OnMessageSent += (message, type) => { if (type == ChatPanel.MessageType.Player) orchestrator.TextToLLM(message, string.Empty); };

        // Subscribe to AI error events — route them to the chat box as red error messages
        orchestrator.OnAIError += (errorMessage) => chatManager.SendChatMessage(errorMessage, "System", ChatPanel.MessageType.Error);
    }
}
