using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    private const float ItemDisplayPosX = 0;
    private const float ItemDisplayPosY = 100;
    private const float ItemDisplayPosZ = 0;
    
    private Player _player;

    public void CreateInventory()
    {
        for (int i = 0; i < _player.inventory.Count; i++)
        {
            ItemData itemData = _player.inventory[i].Data;
            
            AddItemToInventory(itemData, new Vector3(ItemDisplayPosX, ItemDisplayPosY * i, ItemDisplayPosZ));
        }
    }

    private void AddItemToInventory(ItemData itemData, Vector3 position)
    {
        List<GameObject> objects = AssetHelper.GetAssets<GameObject>("ItemDisplayPrefab");
        GameObject itemDisplayFindObject = objects.FirstOrDefault();

        GameObject itemDisplayObject = Instantiate(itemDisplayFindObject, GameObject.Find("Canvas").transform);

        itemDisplayObject.name = $"InventoryItem: {itemData.Name}";
        itemDisplayObject.transform.localPosition = position;

        ItemDisplayUI itemDisplayUI = itemDisplayObject.GetComponent<ItemDisplayUI>();
        
        itemDisplayUI.SetText(itemData.Name, itemData.Description);
    }
}
