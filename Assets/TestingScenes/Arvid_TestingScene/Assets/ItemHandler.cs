using System.Collections.Generic;
using UnityEngine;

public static class ItemHandler
{
    public static Dictionary<string, ItemData> Items = CreateItem();

    public static Dictionary<string, ItemData> CreateItem()
    {
        Dictionary<string, ItemData> items = new Dictionary<string, ItemData>();
        
        items.Add("Prescription_Glasses", new ItemData("Prescription Glasses", ItemType.StatItem, TargetType.None, "Glasses for purposes of seeing.\nIncreases accuracy for both weapons.", stats: new Stats(shootAttack: 5, slashAccuracy: 5)));
        items.Add("Whetstone", new ItemData("Whetstone", ItemType.StatItem, TargetType.None, "Sharpen your blade.\nYour sword deals more damage.", stats: new Stats(slashAttack: 1)));
        items.Add("Larger_Blade", new ItemData("Larger Blade", ItemType.StatItem, TargetType.None, "", stats: new Stats(slashAttack: 2, slashAccuracy: -5)));
        items.Add("Plated_Armour", new ItemData("Plated Armour", ItemType.StatItem, TargetType.None, "Not exactly standard for a pirate.\nIncrease max HP", stats: new Stats(maxHp: 5)));
        items.Add("Rum", new ItemData("Rum", ItemType.StatItem, TargetType.None, "Gods gift to piracy.\nIncrease health and damage but lower accuracy.", stats: new Stats(maxHp: 3, slashAttack: 1, slashAccuracy: -5, shootAttack: 1, shootAccuracy: -5)));
        items.Add("Makeshift_Dagger", new ItemData("Makeshift Dagger", ItemType.EarlyActionItem, TargetType.Pick, "", action: DualwieldAttack));
        items.Add("Rotten_Bird", new ItemData("Rotten Bird", ItemType.LateActionItem, TargetType.Random, "Lays rotten eggs to throw at enemies.\nDealing damage at the end of your turn.\nGets thrown at a random enemy after your turn, dealing 1 neutral damage.", stats: new Stats(neutralAttack: 1), action: GeneralAttack));
        items.Add("Scrap_Scope", new ItemData("Scrap Scope", ItemType.StatItem, TargetType.None, "", stats: new Stats(shootAccuracy: 10)));
        //items.Add("", new ItemData("", ItemType.StatItem, TargetType.None, "", stats: new Stats()));
        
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

    private static void DualwieldAttack(ItemData itemData, Actor user, Actor target)
    {
        if (target is Enemy && user is Player)
        {
            Enemy enemy = (Enemy)target;
            Player player = (Player)user;
            
            player.TypeAttack(player.Stats.SlashAttack / 2, enemy, DamageType.Slash);
        }
        else
        {
            Debug.LogError("Target is not an Enemy!");
        }
    }

    private static void GeneralAttack(ItemData itemData, Actor user, Actor target)
    {
        if (target is Enemy && user is Player)
        {
            Enemy enemy = (Enemy)target;
            Player player = (Player)user;
            
            player.AttackEnemy(itemData.Stats.NeutralAttack, enemy);
        }
        else
        {
            Debug.LogError("Target is not an Enemy!");
        }
    }

    #endregion
}
