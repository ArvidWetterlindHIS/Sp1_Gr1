using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private const float ItemDisplayPosX = 0;
    private const float ItemDisplayPosY = -200;
    private const float ItemDisplayPosZ = 0;

    private const float NonStatItemOffset = 200;

    public static bool CreateInventory()
    {
        Player player = GameObject.Find("Player").GetComponent<Player>();
        
        if (player.inventory.Count == 0)
            return false;
        
        for (int i = 0; i < player.inventory.Count; i++)
        {
            ItemData itemData = player.inventory[i].Data;
            
            AddItemToInventory(itemData, new Vector3(ItemDisplayPosX, ItemDisplayPosY * i, ItemDisplayPosZ));
        }

        return true;
    }

    public static void DestroyInventory()
    {
        var itemDisplayUis = FindObjectsByType<ItemDisplayUI>(FindObjectsSortMode.None);
        
        foreach (var itemDisplayUi in itemDisplayUis)
        {
            Destroy(itemDisplayUi.gameObject);
        }
    }
    

    private static void AddItemToInventory(ItemData itemData, Vector3 position)
    {
        List<GameObject> objects = AssetHelper.GetAssets<GameObject>("ItemDisplayPrefab");
        GameObject itemDisplayFindObject = objects.FirstOrDefault();

        GameObject itemDisplayObject = Instantiate(itemDisplayFindObject, GameObject.Find("Canvas").transform);

        itemDisplayObject.name = $"InventoryItem: {itemData.Name}";
        itemDisplayObject.transform.localPosition = position;

        ItemDisplayUI itemDisplayUI = itemDisplayObject.GetComponent<ItemDisplayUI>();
        
        itemDisplayUI.SetSprite($"Sprite_{itemData.Name}");
        
        if (itemData.ItemType == ItemType.StatItem)
        {
            string statString = "";
            foreach (Stat stat in itemData.Stats)
            {
                if (stat.Value is 0 or 100)
                    continue;

                if (stat.Value < 0)
                {
                    statString += $"{stat.Name}: {stat.Value}, ";
                    continue;
                }
                
                statString += $"{stat.Name}: +{stat.Value}, ";
            }

            statString = statString.Remove(statString.Length - 2, 2);
            
            itemDisplayUI.SetText(itemData.Name, itemData.Description, statString);
            return;
        }

        itemDisplayObject.transform.localPosition = position + new Vector3(NonStatItemOffset, 0, 0);
        itemDisplayUI.SetText(itemData.Name, itemData.Description);
        itemDisplayUI.SetActive(false);
    }
}
