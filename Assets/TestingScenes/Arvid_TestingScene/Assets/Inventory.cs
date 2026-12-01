using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private List<Item> items = new List<Item>();
    
    private List<List<InventorySlot>> slots = new List<List<InventorySlot>>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateSlots(8, 5);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CreateSlots(int width, int height)
    {
        for (int y = 0; y < height; y++)
        {
            slots.Add(new List<InventorySlot>());
            for (int x = 0; x < width; x++)
            {
                InventorySlot slot = InventorySlot.Create(transform, $"InvetorySlot:{x}{y}", new Vector2(x, y));
                slots[y].Add(slot);
            }
        }
    }
}
