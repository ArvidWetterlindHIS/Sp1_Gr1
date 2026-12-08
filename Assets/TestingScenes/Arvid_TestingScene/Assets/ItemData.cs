using System;
using UnityEngine;

public class ItemData
{
    public string Name;
    
    public ItemType ItemType;
    public TargetType TargetType;
    
    public Stats Stats;
    public Action<ItemData, Actor, Actor> ItemAction;
    

    public ItemData(string name, ItemType itemType, TargetType targetType, Stats stats = null, Action<ItemData, Actor, Actor> action = null)
    {
        Name = name;
        
        ItemType = itemType;
        TargetType = targetType;
        
        if (stats != null)
            Stats = stats;
        if (action != null)
            ItemAction = action;
    }
}

