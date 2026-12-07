using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private new SpriteRenderer renderer;
    
    private ItemTypes _itemType;
    private Stats _stats;
    private Action<Actor> _itemAction;

    public ItemTypes GetItemType() { return _itemType; }
    
    public void ApplyStat(Actor target)
    {
        target.Stats.ApplyStats(_stats);
    }

    public void ItemAction(Actor target)
    {
        _itemAction?.Invoke(target);
    }

    public void CreateItemFromItemData(ItemData itemData)
    {
        List<Sprite> sprites = AssetHelper.GetAssets<Sprite>(itemData.Name);
        renderer.sprite = sprites.FirstOrDefault();
        
        _itemType = itemData.ItemType;
        _stats = itemData.Stats;
        _itemAction = itemData.ItemAction;
    }
}
