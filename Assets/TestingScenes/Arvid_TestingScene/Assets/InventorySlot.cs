using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private Vector2 index = new Vector2();

    [SerializeField] private Item containingItem;
    public bool HasItem => containingItem != null;

    public void Initialize(Vector2 index)
    {
        this.index = index;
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
