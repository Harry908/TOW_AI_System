using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LocationDatabase", menuName = "WineGame/LocationDB")]
public class LocationDatabase : ScriptableObject
{
    public List<LocationData> locations;   // easier to edit than a Dictionary

    private Dictionary<string, LocationData> _lookup;
    public void Init()
    {
        _lookup = new Dictionary<string, LocationData>();
        foreach (var l in locations) _lookup[l.id] = l;
    }

    public LocationData Get(string id) => _lookup.TryGetValue(id, out var d) ? d : null;
}
