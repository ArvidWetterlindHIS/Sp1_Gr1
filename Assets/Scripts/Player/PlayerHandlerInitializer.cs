using UnityEngine;

public class PlayerHandlerInitializer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(FindObjectsByType<PlayerHandler>(FindObjectsSortMode.None).Length >= 1)
            return;
    
        GameObject playerHandlerObject = new GameObject("PlayerHandler");
        PlayerHandler playerHandler = playerHandlerObject.AddComponent<PlayerHandler>();
    }
}
