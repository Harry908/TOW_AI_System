using UnityEngine;

[CreateAssetMenu(fileName = "LocationData", menuName = "WineGame/LocationData")]
public class LocationData : ScriptableObject
{
    public string id;
    [TextArea(3, 10)]
    public string description;
}
