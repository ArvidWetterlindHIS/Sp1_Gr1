using UnityEngine;

public class MapInitializer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(FindObjectsByType<MapHandler>(FindObjectsSortMode.None).Length >= 1)
            return;
        
        GameObject mapHandelrObject = new GameObject("MapHandler");
        MapHandler mapHandler = mapHandelrObject.AddComponent<MapHandler>();
    }
}
