using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;          // ← gives us EventTrigger + BaseEventData

public class AI_UIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AI_Orchestrator ai;
    [SerializeField] private TMP_InputField promptInput;
    [SerializeField] private TMP_Text outputText;
    [SerializeField] private Button sayBtn;
    [SerializeField] private Button askLLMBtn;
    [SerializeField] private Button speechBtn;          // talk-and-hold button

    private void Awake()
    {
        sayBtn.onClick.AddListener(OnSayClicked);
        askLLMBtn.onClick.AddListener(OnAskLLMClicked);

        //// ▼ ADD pointer-down / pointer-up events to the speech button
        //AddPointerEvent(speechBtn.gameObject, EventTriggerType.PointerDown, OnSpeechDown);
        //AddPointerEvent(speechBtn.gameObject, EventTriggerType.PointerUp, OnSpeechUp);
    }

    /* ---------- normal clicks ---------- */

    private void OnSayClicked() => ai.Say(promptInput.text);

    private async void OnAskLLMClicked()
    {
        string prompt = promptInput.text;
        string ctx = ai.RAGConfigured()
                    ? await ai.RAGGetContext(prompt, ai.maxResults)
                    : null;

        ai.TextToLLM(prompt, ctx);
    }

    /* ---------- press-and-hold speech ---------- */

    //private void OnSpeechDown(BaseEventData _) => ai.SelectEnterEventHandler(null);
    //private void OnSpeechUp(BaseEventData _) => ai.SelectExitEventHandler(null);

    /* ---------- tiny helper ---------- */

    //private static void AddPointerEvent(GameObject go,
    //                                    EventTriggerType type,
    //                                    UnityEngine.Events.UnityAction<BaseEventData> callback)
    //{
    //    var trig = go.GetComponent<EventTrigger>() ?? go.AddComponent<EventTrigger>();
    //    var entry = new EventTrigger.Entry { eventID = type };
    //    entry.callback.AddListener(callback);
    //    trig.triggers.Add(entry);
    //}
}
