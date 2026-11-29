using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Island : MonoBehaviour
{
    [SerializeField] private string islandName;
    [SerializeField] private Sprite islandMapSprite;
    [SerializeField] private SpriteRenderer islandRenderer;
    [SerializeField] private LineRenderer conectionRenderer;
    [SerializeField] private BoxCollider2D islandCollider2D;
    
    public List<IslandData> connections = new List<IslandData>();
    
    public void Initialize(string islandName, Sprite islandMapSprite, Vector3 islandPosition)
    {
        islandRenderer = gameObject.AddComponent<SpriteRenderer>();
        islandCollider2D = gameObject.AddComponent<BoxCollider2D>();

        islandCollider2D.size = new Vector2(4, 4);
        
        this.islandName = islandName;
        this.islandMapSprite = islandMapSprite;
        transform.position = islandPosition;
        islandRenderer.sprite = islandMapSprite;
    }

    public static Island CreateIsland(string objectName, string islandName, Sprite islandMapSprite, Vector3 islandPosition)
    {
        GameObject islandObject = new GameObject(objectName);
        Island island = islandObject.AddComponent<Island>();
        
        island.Initialize(islandName, islandMapSprite, islandPosition);
        return island;
    }
    
    public static Island CreateIsland(string objectName, IslandData islandData)
    {
        GameObject islandObject = new GameObject(objectName);
        Island island = islandObject.AddComponent<Island>();
        
        island.Initialize(islandData.islandName, islandData.islandMapSprite, islandData.islandPosition);
        return island;
    }

    public IslandData GetData()
    {
        return new IslandData()
        {
            islandObjectName = gameObject.name,
            islandName = islandName, 
            islandMapSprite = islandMapSprite, 
            islandPosition = transform.position,
            connections = connections
        };
    }
    
    public void DrawConections()
    {
        conectionRenderer.positionCount = connections.Count;
    }
    
    public void LoadScene()
    {
        if (SceneHelper.CheckSceneExists(islandName))
            SceneManager.LoadScene(islandName);
    }
}

