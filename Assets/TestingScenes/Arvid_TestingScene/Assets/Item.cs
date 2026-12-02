using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;

public class Item : MonoBehaviour
{
    //[SerializeField] private BoxCollider2D pickUpCollider;
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    public List<ItemSlot> itemSlots = new List<ItemSlot>();
    public int SlotCount => itemSlots.Count;

    public static Item CreateItemFromItemData(ItemData itemData)
    {
        GameObject itemObject = new GameObject(itemData.Name);
        Item item = itemObject.AddComponent<Item>();

        string filterString = itemData.SpriteName + " " + "t:Sprite";
        List<Sprite> sprites = AssetHelper.GetAssets<Sprite>(filterString);

        //item.pickUpCollider = itemObject.AddComponent<BoxCollider2D>();
        item.spriteRenderer = itemObject.AddComponent<SpriteRenderer>();
        
        item.spriteRenderer.sprite = sprites.FirstOrDefault();
        //item.pickUpCollider.size = item.spriteRenderer.size;
        
        CreateItemSlotsFromItemData(itemObject, itemData);
        
        return item;
    }

    private static void CreateItemSlotsFromItemData(GameObject gameObject, ItemData itemData)
    {
        SpriteRenderer renderer = gameObject.GetComponent<SpriteRenderer>();

        Vector2 spriteSize = renderer.bounds.size;

        Vector2 topLeftOffset = new Vector2(-spriteSize.x / 2f + ItemSlot.Size / 2f, spriteSize.y / 2f - ItemSlot.Size / 2f);
        
        foreach (Vector2 index in itemData.SlotIndexes)
        {
            ItemSlot itemSlot = ItemSlot.Create(gameObject.transform, topLeftOffset, "itemSlot", index);
        }
    }

    public bool CanPlace()
    {
        bool canPlace = false;
        
        foreach (ItemSlot slots in itemSlots)
        {
            Collider2D inventoryCollider = slots.GetClosetsOverlap(out float distance);
            InventorySlot inventorySlot = inventoryCollider.GetComponent<InventorySlot>();

            if (inventorySlot.HasItem || inventoryCollider == null || distance > ItemSlot.Size)
            {
                canPlace = false;
            }
        }

        if (!canPlace)
            return false;

        return true;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    
    // Update is called once per frame
    void Update()
    {
 
    }

    public bool CanPlacedOnIndex()
    {
        return true;
    }
}
