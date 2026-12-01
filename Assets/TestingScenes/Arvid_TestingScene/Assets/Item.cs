using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public int SlotCount => slotIndexes.Count;

    public List<Vector2> slotIndexes = new List<Vector2>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
