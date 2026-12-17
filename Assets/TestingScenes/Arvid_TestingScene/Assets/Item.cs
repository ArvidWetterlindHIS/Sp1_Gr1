using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class Item : MonoBehaviour
{
    [SerializeField] private new SpriteRenderer renderer;

    private ItemType _itemType;
    private TargetType _targetType;

    private ItemData _data;
    public ItemData Data => _data;

    private string _discription;
    public string Discription => _discription;
    
    private Stats _stats;
    private Action<ItemData, Actor, Actor> _itemAction;

    public ItemType GetItemType() { return _itemType; }
    public TargetType GetTargetType() { return _targetType; }
    public Stats GetStats() { return _stats; }
    
    public void AddStats(Actor target)
    {
        target.Stats.AddStats(_stats);
    }

    public void ItemAction(ItemData itemData, Actor user ,Actor target)
    {
        _itemAction?.Invoke(itemData, user, target);
    }

    public static Item CreateItemFromItemData(ItemData itemData)
    {
        GameObject itemObject = new GameObject(itemData.Name);
        Item item = itemObject.AddComponent<Item>();

        item.renderer = itemObject.AddComponent<SpriteRenderer>();
        
        List<Sprite> sprites = AssetHelper.GetAssets<Sprite>(itemData.Name);
        item.renderer.sprite = sprites.FirstOrDefault();

        item._data = itemData;

        item._discription = itemData.Description;
        
        item._itemType = itemData.ItemType;
        item._targetType = itemData.TargetType;
        
        item._stats = itemData.Stats;
        item._itemAction = itemData.ItemAction;

        return item;
    }

    public static Actor RandomTarget(List<Actor> actors)
    {
        int randomIndex = Random.Range(0, actors.Count);
        return actors[randomIndex];
    }
}
