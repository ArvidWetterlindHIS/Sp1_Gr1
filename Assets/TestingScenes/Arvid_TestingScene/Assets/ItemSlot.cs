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
        distance = 0;
        Collider2D closetsOverlap = new Collider2D();
        
        List<Collider2D> overlaps = new List<Collider2D>();
        slotCollider2D.Overlap(ContactFilter2D.noFilter, overlaps);

        if (overlaps.Count <= 0)
            return null;
        
        overlaps = overlaps.Where(c => c.CompareTag("SlotColliderInventory")).ToList();

        float minDistance = float.MaxValue;
        foreach (Collider2D slotCollider in overlaps)
        {
            float slotDistance = Vector2.Distance(slotCollider2D.transform.position, slotCollider.transform.position);

            if (slotDistance < minDistance)
            {
                minDistance = slotDistance;
                closetsOverlap = slotCollider;
            }
        }

        distance = minDistance;
        return closetsOverlap;
    }
}
