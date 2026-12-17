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
        items.Add("Larger_Blade", new ItemData("Larger Blade", ItemType.StatItem, TargetType.None, "Almost cartoonish.\nIncreases damage but lowers accuracy", stats: new Stats(slashAttack: 2, slashAccuracy: -5)));
        items.Add("Plated_Armour", new ItemData("Plated Armour", ItemType.StatItem, TargetType.None, "Not exactly standard for a pirate.\nIncrease max HP", stats: new Stats(maxHp: 5,hp: 5)));
        items.Add("Rum", new ItemData("Rum", ItemType.StatItem, TargetType.None, "Gods gift to piracy.\nIncrease health and damage but lower accuracy.", stats: new Stats(maxHp: 3,hp: 3, slashAttack: 1, slashAccuracy: -5, shootAttack: 1, shootAccuracy: -5)));
        items.Add("Makeshift_Dagger", new ItemData("Makeshift Dagger", ItemType.LateActionItem, TargetType.Pick, "It's not perfect but then again neither are you.\nAllows another weaker attack on your turn.", action: DualwieldAttack));
        items.Add("Rotten_Bird", new ItemData("Rotten Bird", ItemType.LateActionItem, TargetType.Random, "Lays rotten eggs to throw at enemies.\nDealing damage at the end of your turn.\nGets thrown at a random enemy after your turn, dealing 1 neutral damage.", stats: new Stats(neutralAttack: 1), action: GeneralAttack));
        items.Add("Scrap_Scope", new ItemData("Scrap Scope", ItemType.StatItem, TargetType.None, "We live and die by our salvaging.\nIncreases shoot accuracy.", stats: new Stats(shootAccuracy: 10)));
        items.Add("The_Two_Ring", new ItemData("The Two Ring", ItemType.StatItem, TargetType.None, "You feel compelled to take it.\nLower accuracies but MUCH higher damage.", stats: new Stats(maxHp:-4,shootAccuracy: -10,slashAccuracy: -5,slashAttack: 2,shootAttack: 6)));
        items.Add("Silver_Cross", new ItemData("Silver Cross", ItemType.StatItem, TargetType.None, "In nomine Patris, et Filii, et Spiritus Sancti; amen.\nIncreases accuracies.", stats: new Stats(shootAccuracy: 5,slashAccuracy: 2,maxHp: 2)));
        items.Add("Exquisite_Painting", new ItemData("Exquisite Painting", ItemType.StatItem, TargetType.None, "A truly beautiful piece.\nIt's serenity increases all your stats.", stats: new Stats(shootAccuracy: 5,slashAccuracy: 5,maxHp: 2, shootAttack: 1,slashAttack: 1)));
        items.Add("Other_Exquisite_Painting", new ItemData("Other Exquisite Painting", ItemType.StatItem, TargetType.None, "Another equally beautiful piece.\nIt's serenity also increases all your stats.", stats: new Stats(shootAccuracy: 5,slashAccuracy: 5,maxHp: 2,hp: 2, shootAttack: 1,slashAttack: 1)));
        items.Add("Shoddy_Armour", new ItemData("Shoddy Armour", ItemType.StatItem, TargetType.None, "Poor craftsmanship, but who are you to complain\nGrants some protection", stats: new Stats(maxHp: 2,hp: 2)));
        items.Add("Massive_Sword", new ItemData("Massive Sword", ItemType.StatItem, TargetType.None, "Frankly a ridiculous size for a sword.\nMassively increase damage and decrease accuracy.", stats: new Stats(slashAccuracy: -25,slashAttack: 4)));
        items.Add("Shitty_Balloon_Animal", new ItemData("Shitty Balloon Animal", ItemType.StatItem, TargetType.None, "", stats: new Stats()));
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
        
            Debug.LogError("Target is not an Enemy!");
        }
    }

    private static void Duaelse
                                                               {lwieldAttack(ItemData itemData, Actor user, Actor target)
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
