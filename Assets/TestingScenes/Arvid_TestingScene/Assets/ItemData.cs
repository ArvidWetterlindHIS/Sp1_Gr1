using System;
using UnityEngine;

public class ItemData
{
    public string Name;
    
    public ItemType ItemType;
    public TargetType TargetType;

    public string Description;
    
    public int TotalUses;
    public int Uses;
    
    public Stats Stats;
    public Action<ItemData, Actor, Actor> ItemAction;
    

    public ItemData(string name, ItemType itemType, TargetType targetType, string description, int totalUses = 0, Stats stats = null, Action<ItemData, Actor, Actor> action = null)
    {
        Name = name;

        TotalUses = totalUses;
        Uses = totalUses;

        Description = description;
        
        ItemType = itemType;
        TargetType = targetType;
        
        if (stats != null)
            Stats = stats;
        if (action != null)
            ItemAction = action;
    }
}

