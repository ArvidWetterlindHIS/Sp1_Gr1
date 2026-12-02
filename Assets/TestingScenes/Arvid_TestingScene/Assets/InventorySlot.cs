using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private Vector2 index = new Vector2();
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private BoxCollider2D slotCollider2D;

    [SerializeField] private Item containingItem;
    public bool HasItem => containingItem != null;

    public void Initialize(Vector2 index)
    {
        List<Sprite> sprites = AssetHelper.GetAssets<Sprite>("InvetorySlotPlaceholder t:Sprite");
        
        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        slotCollider2D = gameObject.AddComponent<BoxCollider2D>();
        
        this.index = index;

        spriteRenderer.sprite = sprites.FirstOrDefault();
        slotCollider2D.size = spriteRenderer.size;
        slotCollider2D.isTrigger = true;

        gameObject.tag = "SlotColliderInventory";
    }

    public static InventorySlot Create(Transform parent, string objectName, Vector2 index)
    {
        GameObject slotObject = new GameObject(objectName);
        slotObject.transform.SetParent(parent);
        
        InventorySlot slot = slotObject.AddComponent<InventorySlot>();
        slot.Initialize(index);
        
        return slot;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
