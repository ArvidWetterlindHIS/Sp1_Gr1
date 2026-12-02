using System.Collections.Generic;
using UnityEngine;

public class ItemData
{
    public string Name;
    public string SpriteName;
    public List<Vector2> SlotIndexes;

    public ItemData(string name, string spriteName, List<Vector2> slotIndexes)
    {
        Name = name;
        SpriteName = spriteName;
        SlotIndexes = slotIndexes;
    }
}
