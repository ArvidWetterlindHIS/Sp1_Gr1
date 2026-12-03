using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Asset Registry")]
public class AssetRegistry : ScriptableObject
{
    public List<Object> assets = new List<Object>();
}