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
    
    private Stats _stats;
    private Action<Actor, Actor> _itemAction;

    public ItemType GetItemType() { return _itemType; }
    public TargetType GetTargetType() { return _targetType; }
    public Stats GetStats() { return _stats; }
    
    public void ApplyStat(Actor target)
    {
        target.Stats.ApplyStats(_stats);
    }

    public void ItemAction(Actor user ,Actor target)
    {
        _itemAction?.Invoke(user, target);
    }

    public void CreateItemFromItemData(ItemData itemData)
    {
        List<Sprite> sprites = AssetHelper.GetAssets<Sprite>(itemData.Name);
        renderer.sprite = sprites.FirstOrDefault();
        
        _itemType = itemData.ItemType;
        _targetType = itemData.TargetType;
        
        _stats = itemData.Stats;
        _itemAction = itemData.ItemAction;
    }

    public static Actor RandomTarget(List<Actor> actors)
    {
        int randomIndex = Random.Range(0, actors.Count);
        return actors[randomIndex];
    }
}
