using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using Assets.Scripts.Context_Test;

public class ChatPanel : MonoBehaviour
{
    public static ChatPanel Singleton;

    [Header("References")]
    [SerializeField] ChatMessage chatMessagePrefab;
    [SerializeField] CanvasGroup chatContent;
    [SerializeField] TMP_InputField chatInput;
    [SerializeField] ScrollRect scrollRect;
    [SerializeField] Button newMessageButton;

    [Header("Settings")]
    public string playerName;
    [Tooltip("Maximum number of messages to display.")]
    [SerializeField] private int maxMessages = 100;

    public event Action<string, MessageType> OnMessageSent;

    private readonly Queue<GameObject> messageQueue = new();

    private bool IsScrollable() => scrollRect.content.rect.height > scrollRect.viewport.rect.height;
    private bool userIsAtBottom =>
        !IsScrollable() || scrollRect.verticalNormalizedPosition <= 0.001f;

    void Awake()
    {
        Singleton = this;
        newMessageButton.gameObject.SetActive(false);
    }

    void Start()
    {
        scrollRect.onValueChanged.AddListener(OnScrollChanged);

    }

    void OnScrollChanged(Vector2 pos)
    {
        if (userIsAtBottom)
        {
            newMessageButton.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            SendChatMessage(chatInput.text, playerName, MessageType.Player);
            OnMessageSent?.Invoke(chatInput.text, MessageType.Player);
            chatInput.text = "";
        }
    }

    public enum MessageType { Player, NPC, System, Error }

    // public method for things to send messages in this panel.
    public void SendChatMessage(string message, string sender = null, MessageType type = MessageType.System)
    {
        if (string.IsNullOrWhiteSpace(message)) return;

        string fullMessage = $"{sender} > {message}";
        AddMessage(fullMessage, type);
    }

    private void AddMessage(string message, MessageType type)
    {
        bool wasAtBottom = userIsAtBottom;

        ChatMessage newMsg = Instantiate(chatMessagePrefab, chatContent.transform);
        newMsg.SetText(message, type, DateTime.Now);
        messageQueue.Enqueue(newMsg.gameObject);

        // Trim old messages
        if (messageQueue.Count > maxMessages)
        {
            Destroy(messageQueue.Dequeue());
        }

        Canvas.ForceUpdateCanvases();

        if (wasAtBottom)
        {
            scrollRect.verticalNormalizedPosition = 0f;
            newMessageButton.gameObject.SetActive(false);
        }
        else
        {
            newMessageButton.gameObject.SetActive(true);
        }
    }

    public void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
        newMessageButton.gameObject.SetActive(false);
    }

    // Wrapper for UnityEvent hookup
    //public void HandleKeyboardSubmit(KeyboardTextEventArgs args)
    //{
    //    if (string.IsNullOrWhiteSpace(args.keyboardText)) return;

    //    SendChatMessage(args.keyboardText, playerName, MessageType.Player);
    //    OnMessageSent?.Invoke(args.keyboardText, MessageType.Player);
    //}

}
