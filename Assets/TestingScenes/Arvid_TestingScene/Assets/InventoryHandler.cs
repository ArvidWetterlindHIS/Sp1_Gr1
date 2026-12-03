using UnityEngine;

public class InventoryHandler : MonoBehaviour
{
    private Canvas _canvas;
    private InventoryData _inventoryData;
        
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (FindObjectsByType<Inventory>(FindObjectsSortMode.None).Length >= 1)
            return;

        _canvas = gameObject.AddComponent<Canvas>();
        
        Inventory.CreateInventoryFromData("Inventory", _inventoryData);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
