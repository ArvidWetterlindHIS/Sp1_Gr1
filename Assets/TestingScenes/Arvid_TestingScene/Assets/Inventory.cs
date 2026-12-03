using System.Collections.Generic;
using System.Linq;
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
        Item.CreateItemFromItemData(ItemHelper.GetItemDataByID(1));
        Item.CreateItemFromItemData(ItemHelper.GetItemDataByID(2));
    }

    // Update is called once per frame
    void Update()
    {
        MoveItem();
    }

    public static void CreateInventoryFromData(string objectName, InventoryData inventoryData)
    {
        GameObject inventoryObject = new GameObject(objectName);
        Inventory inventory = inventoryObject.AddComponent<Inventory>();
        
        inventory.CreateSlots(8, 5, new Vector2(1f, 1f),1);

        if (inventoryData.items.Count <= 0)
            return;
        
        foreach (ItemData itemData in inventoryData.items)
        {
            Item.CreateItemFromItemData(itemData);
        }
    }
    
    public void MoveItem()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mousePosition);

        if (hit != null && hit.CompareTag("SlotColliderItem") && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Item item = hit.GetComponentInParent<Item>();
            movingItem = item;
            RemoveItem(movingItem);
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && movingItem != null)
        {
            PlaceItem();
        }

        if (movingItem == null)
            return;
        
        movingItem.transform.position = new Vector3(mousePosition.x, mousePosition.y, -5);
    }

    private void PlaceItem()
    {
        if (!movingItem.CanPlace(out List<InventorySlot> targetSlot))
        {
            movingItem = null;
            return;
        }
            
        ItemSlot anchor = movingItem.itemSlots[0];

        Collider2D inventoryCollider = anchor.GetClosetsOverlap(out float distance);

        Vector3 inventorySlotPosition = inventoryCollider.transform.position;
        
        Vector3 anchorOffset = anchor.transform.position - movingItem.transform.position;

        movingItem.transform.position = inventorySlotPosition - anchorOffset;

        movingItem.transform.position = new Vector3(movingItem.transform.position.x, movingItem.transform.position.y, movingItem.transform.position.z - 1);
            
        foreach (InventorySlot slot in targetSlot)
        {
            slot.containingItem = movingItem;
        }
        
        items.Add(movingItem.ItemData);
        movingItem = null;
    }
    
    
    private void RemoveItem(Item item)
    {
        items.RemoveAll(c => c == item.ItemData);
        
        foreach (List<InventorySlot> row in slots)
        {
            foreach (InventorySlot slot in row)
            {
                if (slot.containingItem == item)
                {
                    slot.containingItem = null;
                }
            }
        }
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
