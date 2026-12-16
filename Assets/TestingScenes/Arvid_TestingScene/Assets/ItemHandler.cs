using System.Collections.Generic;
using UnityEngine;

public static class ItemHandler
{
    public static Dictionary<string, ItemData> Items = CreateItem();

    public static Dictionary<string, ItemData> CreateItem()
    {
        Dictionary<string, ItemData> items = new Dictionary<string, ItemData>();
        
        items.Add("TestItemStats" ,new ItemData("TestItemStats", ItemType.StatItem, TargetType.Player, "Ite", stats: new Stats(neutralAttack: 1, slashAttack: 1, shootAttack: 1)));
        items.Add("TestItemAction1", new ItemData("TestItemAction1", ItemType.EarlyActionItem, TargetType.Random, "T", stats: new Stats(neutralAttack: 1) , action: DoSomething));
        items.Add("TestItemAction2", new ItemData("TestItemAction2", ItemType.EarlyActionItem, TargetType.Pick, "", stats: new Stats(neutralAttack: 1) , action: DoSomething));
        items.Add("TestItemAction3", new ItemData("TestItemAction3", ItemType.LateActionItem, TargetType.Pick, "", stats: new Stats(neutralAttack: 1) , action: DoSomething));
        
        return items;
    }

    #region ItemActions

    private static void DoSomething(ItemData itemData ,Actor user, Actor target)
    {
        if (target is Enemy && user is Player)
        {
            Enemy enemy = (Enemy)target;
            Player player = (Player)user;
            
            player.AttackEnemy(itemData.Stats.NeutralAttack, enemy, DamageType.None);
        }
        else
        {
            Debug.LogError("Target is not an Enemy!");
        }
    }

    #endregion
}
