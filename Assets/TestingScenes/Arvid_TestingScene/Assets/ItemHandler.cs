using System.Collections.Generic;
using UnityEngine;

public static class ItemHandler
{
    public static Dictionary<int, ItemData> Items = CreateItem();

    public static Dictionary<int, ItemData> CreateItem()
    {
        Dictionary<int, ItemData> items = new Dictionary<int, ItemData>();
        
        items.Add(0 ,new ItemData("TestItemStats", ItemType.StatItem, TargetType.Player, stats: new Stats(attack: 1)));
        items.Add(1, new ItemData("TestItemAction", ItemType.EarlyActionItem, TargetType.Random, stats: new Stats(attack: 1) , action: DoSomething));
        items.Add(2, new ItemData("TestItemAction", ItemType.EarlyActionItem, TargetType.Pick, stats: new Stats(attack: 1) , action: DoSomething));
        items.Add(3, new ItemData("TestItemAction", ItemType.LateActionItem, TargetType.Pick, stats: new Stats(attack: 1) , action: DoSomething));
        
        return items;
    }

    #region ItemActions

    private static void DoSomething(ItemData itemData ,Actor user, Actor target)
    {
        if (target is Enemy && user is Player)
        {
            Enemy enemy = (Enemy)target;
            Player player = (Player)user;
            
            player.AttackEnemy(itemData.Stats.Attack, enemy);
        }
        else
        {
            Debug.LogError("Target is not an Enemy!");
        }
    }

    #endregion
}
