using System.Threading.Tasks;
using UnityEngine;
using System;

/// <summary>
/// Main placeholder for all AI related components
/// </summary>
public class AI_Orchestrator : MonoBehaviour
{
    // Events
    public event Action OnSTTStarted;
    public event Action<string> OnSTTCompleted; // string of the player's spoken input
    public event Action OnLLMStarted;
    public event Action<string> OnLLMCompleted; // string of the LLM response
    public event Action OnTTSStarted;
    public event Action<string> OnAIError;      // user-facing error message for the chat box

    // Voice Commands
    public VoiceCommandService commandService { get; private set; } = new VoiceCommandService();


    [Header("Speech to Text")]
    [SerializeField] public STT_Groq_OpenAI sttGroqOpenAI;
    [SerializeField] public STT_HF_OpenAI sttHFOpenAI;
    [SerializeField] public STT_11_Labs stt11Labs;

    [Header("LLM")]
    [SerializeField] public LLM_Groq llmGroq;
    [SerializeField] public LLM_Google llmGoogle;
    [SerializeField] public LLM_Ollama llmOllama;

    [Header("RAG")]
    [SerializeField] public RAG_MariaDB ragMariaDB;       //Future
    [SerializeField] public int maxResults;

    [Header("Text to Speech")]
    [SerializeField] public TTS_RA_OpenAI ttsRAOpenAI;
    [SerializeField] public TTS_RA_Speach ttsRASpeach;
    [SerializeField] public TTS_SF_Simba ttsSFSimba;
    [SerializeField] public TTS_11_Labs tts11Labs;

    [Header("Text to Image")]
    [SerializeField] public TTI_HF_SDXLB ttiHFSDXLB;

    //[Header("Text to Mesh")]
    //[SerializeField] public TTM_Sloyd_API ttmSloyd;       //Deprecated 


    //This initializes all AI components AFTER the API keys were read from the APIKeys file

    public void Init()
    {
        foreach (var d in Microphone.devices)
            Debug.Log($"Mic device: {d}");

        if (llmGoogle) llmGoogle.Init();
        if (llmGroq) llmGroq.Init();
        if (llmOllama) llmOllama.Init();

        if (ragMariaDB) ragMariaDB.Init();

        if (sttGroqOpenAI) sttGroqOpenAI.Init();
        if (sttHFOpenAI) sttHFOpenAI.Init();
        if (stt11Labs) stt11Labs.Init();

        if (ttiHFSDXLB) ttiHFSDXLB.Init();

        //if (ttmSloyd) ttmSloyd.Init();    Deprecated

        if (tts11Labs) tts11Labs.Init();
        if (ttsRAOpenAI) ttsRAOpenAI.Init();
        if (ttsRASpeach) ttsRASpeach.Init();
        if (ttsSFSimba) ttsSFSimba.Init();
    }

    private void Start()
    {
        if (sttHFOpenAI) sttHFOpenAI.OnSTTCompleted += (input) => OnSTTCompleted?.Invoke(input);
        if (sttGroqOpenAI) sttGroqOpenAI.OnSTTCompleted += (input) => OnSTTCompleted?.Invoke(input);

        if (llmGroq) llmGroq.OnLLMCompleted += (response) => OnLLMCompleted?.Invoke(response);
    }

    //Generalized Say command - Expand here for new services!
    public void Say(string input)
    {
        if (ttsSFSimba)     ttsSFSimba.Say(input);
        if (ttsRAOpenAI)    ttsRAOpenAI.Say(input);
        if (ttsRASpeach)    ttsRASpeach.Say(input);
        if (tts11Labs)      tts11Labs.Say(input);
    }


    //Generalized TextToLLM command - Expand here for new services!
    public void TextToLLM(string input, string context)
    {
        // Let command service try to intercept first
        if (commandService != null && commandService.TryExecuteCommand(input))
            return;

        // If no command was executed, proceed with LLM processing
        if (llmGroq)        llmGroq.TextToLLM(input, context);
        if (llmGoogle)      llmGoogle.TextToLLM(input, context);
        if (llmOllama)      llmOllama.TextToLLM(input, context);
    }

    public void StartSpeaking()
    {
        if (stt11Labs) stt11Labs.StartSpeaking();
        if (sttGroqOpenAI) sttGroqOpenAI.StartSpeaking();
        if (sttHFOpenAI) sttHFOpenAI.StartSpeaking();
    }


    //Generalized TextToImage command - Expand here for new services!
    public void TextToImage(string input)
    {
        if (ttiHFSDXLB)     ttiHFSDXLB.GetImage(input);
    }


    //Generalized TextToMesh commands - Expand here for new services!
    public void TTMCreate(string input)
    {
        //if (ttmSloyd)       ttmSloyd.Create(input);   //deprecated
    }

    public void TTMEdit(string input)
    {
        //if (ttmSloyd)       ttmSloyd.Edit(input);     //deprecated
    }

    public void TTMDelete()
    {
        //if (ttmSloyd)       ttmSloyd.Delete();        //deprecated
    }

    //Non-async call ro retrieve Context from a RAG database
    // - all RAG systems must implement a .GetContext method
    // - add new services here to ensure consistent calls via aiO.RAGGetContext
    public async Task<string> RAGGetContext(string prompt, int numberOfResults)
    {
        if (ragMariaDB)
        {
            return await ragMariaDB.GetContext(prompt, numberOfResults);
        }
        else return null;
    }

    //Check whether to use RAG or not 
    public bool RAGConfigured()
    {
        return (ragMariaDB == null ? false : true);
    }


    /// <summary>
    /// Central error reporting method — all AI services call this to surface errors to the player chat
    /// Classifies the error type and formats a user-friendly message
    /// </summary>
    /// <param name="serviceName">Short name of the service, e.g. "STT", "LLM", "TTS"</param>
    /// <param name="serviceProvider">Provider name, e.g. "Groq", "Speechify", "ElevenLabs"</param>
    /// <param name="requestError">The raw error string from UnityWebRequest.error</param>
    /// <param name="responseCode">HTTP response code (0 if unavailable)</param>
    /// <param name="responseBody">Optional response body for additional detail</param>
    public void ReportError(string serviceName, string serviceProvider, string requestError, long responseCode = 0, string responseBody = "")
    {
        string errorCategory = ClassifyError(requestError, responseCode);
        string userMessage = FormatErrorForChat(serviceName, serviceProvider, errorCategory, requestError, responseCode);

        Debug.LogError($"[AI_ERROR] {serviceName}/{serviceProvider}: {requestError} (HTTP {responseCode})");
        OnAIError?.Invoke(userMessage);
    }

    /// <summary>
    /// Classifies errors into user-understandable categories
    /// </summary>
    private string ClassifyError(string error, long httpCode)
    {
        if (string.IsNullOrEmpty(error)) error = "";
        string errorLower = error.ToLower();

        // Network / connectivity issues
        if (errorLower.Contains("cannot resolve") || errorLower.Contains("could not resolve")
            || errorLower.Contains("network") || errorLower.Contains("no internet")
            || errorLower.Contains("cannot connect") || errorLower.Contains("connection refused"))
            return "NETWORK";

        // Timeout
        if (errorLower.Contains("timeout") || errorLower.Contains("timed out"))
            return "TIMEOUT";

        // HTTP status code classification
        switch (httpCode)
        {
            case 401:
            case 403:
                return "AUTH";
            case 429:
                return "RATE_LIMIT";
            case 400:
                return "BAD_REQUEST";
            case 404:
                return "NOT_FOUND";
            case >= 500 and <= 599:
                return "SERVER";
        }

        return "UNKNOWN";
    }

    /// <summary>
    /// Formats the error into a player-readable chat message
    /// </summary>
    private string FormatErrorForChat(string serviceName, string provider, string category, string rawError, long httpCode)
    {
        string prefix = $"[{serviceName}] ";

        switch (category)
        {
            case "NETWORK":
                return prefix + $"Can't reach {provider}. Check your internet/wifi connection.";
            case "TIMEOUT":
                return prefix + $"{provider} took too long to respond. Try again in a moment.";
            case "AUTH":
                return prefix + $"{provider} rejected the API key (HTTP {httpCode}). Check configuration.";
            case "RATE_LIMIT":
                return prefix + $"{provider} rate limit exceeded. Wait a moment before trying again.";
            case "BAD_REQUEST":
                return prefix + $"{provider} rejected the request (HTTP 400). The input may be invalid.";
            case "NOT_FOUND":
                return prefix + $"{provider} endpoint not found (HTTP 404). The service may have changed.";
            case "SERVER":
                return prefix + $"{provider} is having issues (HTTP {httpCode}). Try again later.";
            default:
                return prefix + $"{provider} error: {rawError}";
        }
    }


    //Event handlers for XR Interaction Toolkit Select Interactions
    // Moved from the individual STT components to the AI Orchestrator
    //public void SelectEnterEventHandler(SelectEnterEventArgs eventArgs)
    //{
    //    StartSpeaking();
    //}

    //public void SelectExitEventHandler(SelectExitEventArgs eventArgs)
    //{
    //    Microphone.End(null);
    //}

    // Event handlers for button press interactions
    public void HandleButtonPressed()
    {
        GetComponent<Animator>().SetBool("isTalking", false);
        if (tts11Labs) tts11Labs.StopAllCoroutines();
        if (ttsRAOpenAI) ttsRAOpenAI.StopAllCoroutines();
        if (ttsRASpeach) ttsRASpeach.StopAllCoroutines();
        if (ttsSFSimba) ttsSFSimba.StopAllCoroutines();
        GetComponent<AudioSource>().Stop();

        StartSpeaking();
    }

    public void HandleButtonReleased()
    {
        Microphone.End(null);
    }


}
