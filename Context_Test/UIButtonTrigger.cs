using UnityEngine;

public class UIButtonTrigger : MonoBehaviour
{
    [SerializeField] private AI_Orchestrator orchestrator;

    // Called on pointer down
    public void OnButtonDown()
    {
        //orchestrator.StopAllCoroutines();
        Debug.Log("UI Button pressed — start recording");
        orchestrator.HandleButtonPressed();
    }

    // Called on pointer up
    public void OnButtonUp()
    {
        Debug.Log("UI Button released — stop recording");
        orchestrator.HandleButtonReleased();
    }
}
