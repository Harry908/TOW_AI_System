using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonTrigger : MonoBehaviour
{
    [SerializeField] private InputActionReference buttonAction;
    [SerializeField] private AI_Orchestrator orchestrator;

    private void OnEnable()
    {
        if (buttonAction != null)
        {
            buttonAction.action.started += OnButtonPressed;
            buttonAction.action.canceled += OnButtonReleased;
            buttonAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (buttonAction != null)
        {
            buttonAction.action.started -= OnButtonPressed;
            buttonAction.action.canceled -= OnButtonReleased;
            buttonAction.action.Disable();
        }
    }

    private void OnButtonPressed(InputAction.CallbackContext context)
    {
        Debug.Log("Button held down — start recording");
        orchestrator.HandleButtonPressed();
    }

    private void OnButtonReleased(InputAction.CallbackContext context)
    {
        Debug.Log("Button released — stop recording");
        orchestrator.HandleButtonReleased();
    }

}
