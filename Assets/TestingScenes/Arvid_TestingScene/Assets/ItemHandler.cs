using System.Collections.Generic;
using UnityEngine;

public class ItemHandler : MonoBehaviour
{
    public Dictionary<int, ItemData> Items = new Dictionary<int, ItemData>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CreateItem()
    {
        Items.Add(0 ,new ItemData("TestItemStats", ItemTypes.StatItem, stats: new Stats(attack: 10)));
        Items.Add(1, new ItemData("TestItemAction", ItemTypes.ActionItemEarly));
    }

    #region ItemActions

    private void DoSomething(Actor user, Actor target)
    {
        target.TakeDamage(user.Damage);
    }

    #endregion
}
