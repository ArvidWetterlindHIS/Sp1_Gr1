using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public struct IslandData
{
    public string IslandObjectName;
    public string IslandName;
    public Sprite IslandMapSprite;
    public Vector3 IslandPosition;

    public IslandType IslandType;
    public LocationType LocationType;

    public List<IslandData> Connections;

    public void SetSceneToLoad(IslandType islandType, LocationType locationType, List<List<string>> eventIslands)
    {
        switch (islandType)
        {
            case IslandType.Combat:
                IslandName = GetCombatScene(locationType);
                break;
            case IslandType.Event:
                IslandName = GetEventScene(locationType, eventIslands);
                break;
            case IslandType.Random:
                IslandName = Random.Range(1, 0) == 0 ? GetEventScene(locationType, eventIslands) : GetCombatScene(locationType);
                break;
        }
    }

    private string GetCombatScene(LocationType locationType) => locationType switch
    {
        LocationType.Forest => "IslandForestCombat",
        LocationType.Mountains => "IslandMountainsCombat",
        LocationType.Town => "IslandTownCombat",
        LocationType.Volcano => "IslandVolcanoCombat",
        _ => throw new Exception("Invalid Island")
    };

    private string GetEventScene(LocationType locationType, List<List<string>> eventIslands) => locationType switch
    {
        LocationType.Forest => eventIslands[(int)LocationType.Forest][Random.Range(0, eventIslands[(int)LocationType.Forest].Count)],
        LocationType.Mountains => eventIslands[(int)LocationType.Mountains][Random.Range(0, eventIslands[(int)LocationType.Mountains].Count)],
        LocationType.Town => eventIslands[(int)LocationType.Town][Random.Range(0, eventIslands[(int)LocationType.Town].Count)],
        LocationType.Volcano => eventIslands[(int)LocationType.Volcano][Random.Range(0, eventIslands[(int)LocationType.Volcano].Count)],
        _ =>throw new Exception("Invalid Island")
    };
    
    public static bool operator ==(IslandData value1, IslandData value2)
    {
        return value1.IslandName == value2.IslandName &&
               value1.IslandObjectName == value2.IslandObjectName &&
               value1.IslandMapSprite == value2.IslandMapSprite &&
               value1.IslandPosition == value2.IslandPosition;
    }

    public static bool operator !=(IslandData value1, IslandData value2)
    {
        return value1.IslandName != value2.IslandName ||
               value1.IslandObjectName != value2.IslandObjectName ||
               value1.IslandMapSprite != value2.IslandMapSprite ||
               value1.IslandPosition != value2.IslandPosition;
    }

    public override bool Equals(object obj)
    {
        return obj is IslandData other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(
            IslandName,
            IslandObjectName,
            IslandMapSprite,
            IslandPosition
        );
    }
}