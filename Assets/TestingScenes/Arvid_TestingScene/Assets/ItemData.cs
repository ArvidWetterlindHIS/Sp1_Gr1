using System;
using UnityEngine;

public class ItemData
{
    public string Name;
    
    public ItemTypes ItemType;
    public Stats Stats;
    public Action<Actor> ItemAction;
    

    public ItemData(string name, ItemTypes itemType, Stats stats = null, Action<Actor> action = null)
    {
        Name = name;
        ItemType = itemType;
        
        if (stats != null)
            Stats = stats;
        if (action != null)
            ItemAction = action;
    }
}

