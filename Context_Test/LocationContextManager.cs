using UnityEngine;

public class LocationContextManager : MonoBehaviour
{
    public static LocationContextManager Instance { get; private set; }

    [SerializeField] private LocationDatabase locationDB;
    [SerializeField] public LocationData CurrentLocation;

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        locationDB.Init();          // build dictionary
    }

    public void SetLocation(string id)
    {
        CurrentLocation = locationDB.Get(id);
    }
}
