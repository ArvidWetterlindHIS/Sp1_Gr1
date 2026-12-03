using System.Collections.Generic;
using UnityEngine;

public static class ItemHelper
{
    private static readonly Dictionary<int, ItemData> _items = CreateItems();

    private static Dictionary<int, ItemData> CreateItems()
    {
        Dictionary<int, ItemData> items = new Dictionary<int, ItemData>();

        items.Add(0, new ItemData("TestItem1", "TestItem1", new List<Vector2>()
        {
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(2, 0), new Vector2(2, -1)
        }));
        items.Add(1, new ItemData("TestItem2", "TestItem2", new List<Vector2>()
        {
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, -1), new Vector2(1, -1)
        }));
        items.Add(2, new ItemData("TestItem3", "TestItem3", new List<Vector2>()
        {
            new Vector2(0, -2), new Vector2(1, -2), new Vector2(2, -2), new Vector2(2, -1), new Vector2(2, 0)
        }));
        
        return items;
    }

    public static ItemData GetItemDataByID(int id)
    {
        return _items[id];
    }
}
