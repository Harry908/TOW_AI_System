using UnityEngine;

public class InteractionDescriptor : MonoBehaviour
{
    public string itemName;
    public string itemDescription;

    public string GetSummary()
    {
        return $"{itemName}: {itemDescription}";
    }
}
