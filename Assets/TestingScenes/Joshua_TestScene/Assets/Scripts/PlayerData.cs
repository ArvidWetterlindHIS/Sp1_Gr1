using System.Collections.Generic;
using UnityEngine;

public class PlayerData
{
    public string Name;
    public Stats Stats;

    public List<ItemData> Inventory = new List<ItemData>();

    public static PlayerData PlayerDataFromPlayer(Player player)
    {
        PlayerData playerData = new PlayerData();

        playerData.Name = player.Name;
        playerData.Stats = new Stats(player.Stats);

        foreach (Item item in  player.inventory)
        {
            playerData.Inventory.Add(item.Data);
        }

        return playerData;
    }
}
