using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;

public class Item : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    public ItemData ItemData;
    
    public List<ItemSlot> itemSlots = new List<ItemSlot>();

    public static void CreateItemFromItemData(ItemData itemData)
    {
        GameObject itemObject = new GameObject(itemData.Name);
        Item item = itemObject.AddComponent<Item>();

        item.ItemData = itemData;
        
        string filterString = itemData.SpriteName + " " + "t:Sprite";
        List<Sprite> sprites = AssetHelper.GetAssets<Sprite>(filterString);
        
        item.spriteRenderer = itemObject.AddComponent<SpriteRenderer>();
        item.spriteRenderer.sprite = sprites.FirstOrDefault();
        
        CreateItemSlotsFromItemData(itemObject, item, itemData);
    }

    private static void CreateItemSlotsFromItemData(GameObject gameObject, Item item, ItemData itemData)
    {
        SpriteRenderer renderer = gameObject.GetComponent<SpriteRenderer>();

        Vector2 spriteSize = renderer.bounds.size;

        Vector2 topLeftOffset = new Vector2(-spriteSize.x / 2f + ItemSlot.Size / 2f, spriteSize.y / 2f - ItemSlot.Size / 2f);
        
        foreach (Vector2 index in itemData.SlotIndexes)
        {
            ItemSlot itemSlot = ItemSlot.Create(gameObject.transform, topLeftOffset, "itemSlot", index);
            item.itemSlots.Add(itemSlot);
        }
    }

    public bool CanPlace(out List<InventorySlot> targetSlot)
    {
        targetSlot = new List<InventorySlot>();
        
        foreach (ItemSlot itemSlot in itemSlots)
        {
            Collider2D inventoryCollider = itemSlot.GetClosetsOverlap(out float distance);

            if (inventoryCollider == null)
                return false;

            InventorySlot inventorySlot = inventoryCollider.GetComponent<InventorySlot>();

            if (inventorySlot == null)
                return false;

            if (inventorySlot.HasItem || distance > ItemSlot.Size / 2f)
                return false;
            
            targetSlot.Add(inventorySlot);
        }

        return true;
    }

    public static Vector2 GetSpriteSize(Item item)
    {
        return item.spriteRenderer.bounds.size;
    }
}
