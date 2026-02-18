using UnityEngine;
using UnityEngine.Events;

public class InteractionContextManager : MonoBehaviour
{
    public bool Debugging = false; // Enable for debug logging
    public static InteractionContextManager Instance { get; private set; }

    public InteractionDescriptor Held { get; private set; }
    public InteractionDescriptor Looked { get; private set; }
    public InteractionDescriptor Pointed { get; private set; }

    ///  Useful if UI or gameplay systems want to react
    public UnityEvent OnContextChanged;

    void Awake() => Instance = this;

    private void Start()
    {
        if (Debugging) {
            OnContextChanged.AddListener(() =>
            Debug.Log($"Context changed: Held={Held?.name}, Looked={Looked?.name}, Pointed={Pointed?.name}")
            );
        }
    }

    #region Public setters called by helper components
    public void SetHeld(InteractionDescriptor d) { Held = d; OnContextChanged?.Invoke(); }
    public void ClearHeld() { Held = null; OnContextChanged?.Invoke(); }

    public void SetLooked(InteractionDescriptor d) { Looked = d; OnContextChanged?.Invoke(); }
    public void ClearLooked() { Looked = null; OnContextChanged?.Invoke(); }

    public void SetPointed(InteractionDescriptor d) { Pointed = d; OnContextChanged?.Invoke(); }
    public void ClearPointed() { Pointed = null; OnContextChanged?.Invoke(); }
    #endregion
}
