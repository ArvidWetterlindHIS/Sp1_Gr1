using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] private BoxCollider2D slotCollider2D;

    public const float Size = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Initialize(Vector2 index)
    {
        transform.localPosition = new Vector3(index.x * Size, index.y * Size, 0);

        slotCollider2D = gameObject.AddComponent<BoxCollider2D>();

        slotCollider2D.size = new Vector2(Size, Size);
        slotCollider2D.isTrigger = true;

        gameObject.tag = "SlotColliderItem";
    }

    public static ItemSlot Create(Transform parent, Vector2 offset, string objectName, Vector2 index)
    {
        GameObject slotObject = new GameObject(objectName);
        slotObject.transform.SetParent(parent);

        ItemSlot slot = slotObject.AddComponent<ItemSlot>();
        slot.Initialize(index + offset);

        return slot;
    }

    public Collider2D GetClosetsOverlap(out float distance)
    {
        distance = float.MaxValue;

        List<Collider2D> overlaps = new List<Collider2D>();

        slotCollider2D.Overlap(ContactFilter2D.noFilter, overlaps);

        Collider2D closestOverlap = null;

        overlaps = overlaps.Where(c => c.CompareTag("SlotColliderInventory")).ToList();

        foreach (Collider2D inventoryCollider in overlaps)
        {
            float slotDistance = Vector2.Distance(slotCollider2D.transform.position, inventoryCollider.transform.position);

            if (slotDistance < distance)
            {
                distance = slotDistance;
                closestOverlap = inventoryCollider;
            }
        }

        return closestOverlap;
    }

    public void AddItemToInventorySlot(Item item)
    {
        Collider2D inventorySlotCollider = GetClosetsOverlap(out float distance);
        
        if (inventorySlotCollider == null)
            return;
        
        InventorySlot slot = inventorySlotCollider.GetComponentInParent<InventorySlot>();

        slot.containingItem = item;
    }

    public void RemoveItemFromInvetorySlot()
    {
        Collider2D inventorySlotCollider = GetClosetsOverlap(out float distance);
        
        if (inventorySlotCollider == null)
            return;
            
        InventorySlot slot = inventorySlotCollider.GetComponentInParent<InventorySlot>();

        slot.containingItem = null;
    }
}
