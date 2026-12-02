using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    [SerializeField] private Item movingItem;
    private List<ItemData> items = new List<ItemData>();
    
    private List<List<InventorySlot>> slots = new List<List<InventorySlot>>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateSlots(8, 5, new Vector2(1f, 1f),1);
        Item.CreateItemFromItemData(ItemHelper.GetItemDataByID(0));
    }
    // TODO: Items will not have a list of vector2's but a list of a new class called something like ItemSlot. That
    // TODO: class will check if it is colliding with any inventorySlots. If All ItemSlots of a given item collide with
    // TODO: an empty InventorySlot the item will be allowed to be placed on those slots and added to the inventory.
    // TODO: The ItemSlots are children of the original time and there positions are calculated fron the ItemData.SlotIndexes

    // Update is called once per frame
    void Update()
    {
        MoveItem();
    }
    
    public void MoveItem()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mousePosition);

        if (hit != null && hit.CompareTag("SlotColliderItem") && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Item item = hit.GetComponentInParent<Item>();
            movingItem = item;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && movingItem != null)
        {
            if (movingItem.CanPlace())
                movingItem = null;
            
            
        }

        if (movingItem == null)
            return;
        
        movingItem.transform.position = mousePosition;
    }

    private void CreateSlots(int width, int height, Vector2 slotDifference, float zPosition)
    {
        for (int y = 0; y < height; y++)
        {
            slots.Add(new List<InventorySlot>());
            for (int x = 0; x < width; x++)
            {
                InventorySlot slot = InventorySlot.Create(transform, $"InvetorySlot:{x}{y}", new Vector2(x, y));
                slot.transform.position = new Vector3(x * slotDifference.x, y * slotDifference.y, zPosition);
                slots[y].Add(slot);
            }
        }
    }
}
