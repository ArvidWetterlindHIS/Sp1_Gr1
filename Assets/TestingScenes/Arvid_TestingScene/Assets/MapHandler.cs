using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class MapHandler : MonoBehaviour
{
    private const int height = 10, width = 3; 
    private const float minPosX = -11f, maxPosX = 11f, posY = 5f, posZ = 1f;
    
    private List<List<IslandData>> islandsData = new List<List<IslandData>>();
    private List<List<Island>> islands = new List<List<Island>>();
    
    private List<string> islandNames;
    private List<Sprite> islandSprites;

    private const string mapSceneName = "Arvid_TestScene";

    private IslandData currentIsland;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        
        islandNames = AssetHelper.GetAssetsNames("Island t:Sprite");
        islandSprites = AssetHelper.GetAssets<Sprite>("Island t:Sprite");
        
        CreateIslandData(height: height, width: width, minPosX: minPosX, maxPosX: maxPosX, posY: posY, posZ: posZ);
        CreateIslandsFromData();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mousePosition);

        if (hit != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Island island = hit.GetComponent<Island>();

            if (!IsAllowedToMoveToIsland(island.GetData()))
            {
                Debug.Log($"Can't move to {island.name} because there are no valid connections to it from {currentIsland.islandObjectName}");
                return;
            }
            
            SetCurrentIsland(island);
            island.LoadScene();
        }
    }

    public void LoadbackMap()
    {
        if (SceneHelper.CheckSceneExists(mapSceneName))
        {
            StartCoroutine(LoadbackMapCoroutine());
        }
   }

    private IEnumerator LoadbackMapCoroutine()
    {
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(mapSceneName);
        
        yield return new WaitUntil(() => loadOperation.isDone);
        
        CreateIslandsFromData();
    }

    public void SetCurrentIsland(Island island) { currentIsland = island.GetData(); currentIsland.islandObjectName = island.name; }

    public void SetCurrentIsland(IslandData island) { currentIsland = island; }
    // Todo: Create a LoadBack method to return to the map scene.
    // Todo: Add all relevant checks for loading a scene to only allow loading if the iland is in the connections list of the currant island.
    
    public bool IsAllowedToMoveToIsland(IslandData islandData)
    {
        for (int i = 0; i < currentIsland.connections.Count; i++)
        {
            if (currentIsland.connections[i] == islandData)
                return true;
        }
        
        return false;
    }

    public void CreateIslandData(int height, int width, float minPosX, float maxPosX, float posY, float posZ)
    {
        int startIndex = Random.Range(0, islandNames.Count);
        IslandData startIslandData = new IslandData()
        {
            islandObjectName = "Island00",
            islandName = islandNames[startIndex],
            islandMapSprite = islandSprites[startIndex],
            islandPosition = new Vector3(0, 0, posZ),
            connections = new List<IslandData>()
        };
        
        islandsData.Add(new List<IslandData>());
        islandsData[0].Add(startIslandData);
        
        SetCurrentIsland(startIslandData);
        
        for (int y = 1; y < height; y++)
        {
            islandsData.Add(new List<IslandData>());
            int islandCount = Random.Range(2, width + 1);
            for (int x = 0; x < islandCount; x++)
            {
                int islandIndex = Random.Range(0, islandNames.Count);
                IslandData IslandData = new IslandData()
                {
                    islandObjectName = $"Island{y}{x}",
                    islandName = islandNames[islandIndex],
                    islandMapSprite = islandSprites[islandIndex],
                    islandPosition = new Vector3(CreateIslandXPos(x, islandCount, minPosX, maxPosX), y * posY, posZ),
                    connections = new List<IslandData>()
                };
                
                islandsData[y].Add(IslandData);
            }
        }
        
        int endIndex = Random.Range(0, islandNames.Count);
        IslandData endIslandData = new IslandData()
        {
            islandObjectName = $"Island{height}0",
            islandName = islandNames[endIndex],
            islandMapSprite = islandSprites[endIndex],
            islandPosition = new Vector3(0, height * posY, posZ),
            connections = new List<IslandData>()
        };
        
        islandsData.Add(new List<IslandData>());
        islandsData[height].Add(endIslandData);
    }

    private float CreateIslandXPos(int islandIndex, int islandCount, float minPos, float maxPos)
    {
        float posDiff = maxPos - minPos;
        float absulutXpos = ((islandIndex + 1) * posDiff) / (islandCount + 1);
        
        float truePosX = absulutXpos + minPos;
        return truePosX;
    }

    private void CreateIslandsFromData()
    {
        islands = new List<List<Island>>();
        
        for (int y = 0; y < islandsData.Count; y++)
        {
            islands.Add(new List<Island>());
            for (int x = 0; x < islandsData[y].Count; x++)
            {
                islands[y].Add(Island.CreateIsland($"Island{y}{x}", islandsData[y][x]));
            }
        }
        
        SetConnections(height);
        CreateConnectionsFromData();
    }
    
    private void CreateConnectionsFromData()
    {
        for (int y = 0; y < islandsData.Count; y++)
        {
            for (int x = 0; x < islandsData[y].Count; x++)
            {
                List<IslandData> datas = new List<IslandData>();
                for (int i = 0; i < islandsData[y][x].connections.Count; i++)
                {
                    datas.Add(islandsData[y][x].connections[i]);
                }
                
                islands[y][x].connections = datas;
            }
        }
    }
    
    public void SetConnections(int height)
    {
        int startCount = islands[1].Count;
        
        switch (startCount)
        {
            case 2:
                AddConnection(islandsData[0][0], 0, "1 0");
                AddConnection(islandsData[0][0], 0, "1 1");
                break;
            case 3:
                AddConnection(islandsData[0][0], 0, "1 0");
                AddConnection(islandsData[0][0], 0, "1 1");
                AddConnection(islandsData[0][0], 0, "1 2");
                break;
        }
        
        for (int y = 1; y < islands.Count - 1; y++)
        {
            int bottomCount = islands[y].Count;
            int topCount = islands[y + 1].Count;
            switch (bottomCount)
            {
                case 2:
                    switch (topCount)
                    {
                        case 2:
                            AddConnection(islandsData[y][0], y, "2 0");
                            AddConnection(islandsData[y][1], y, "2 1");
                            continue;
                        case 3:
                            AddConnection(islandsData[y][0], y, "3 01");
                            AddConnection(islandsData[y][1], y, "3 12");
                            continue;
                    }
                continue;
                case 3:
                    switch (topCount)
                    {
                        case 2:
                            AddConnection(islandsData[y][0], y, "2 0");
                            AddConnection(islandsData[y][1], y, "2 01");
                            AddConnection(islandsData[y][2], y, "2 1");
                            continue;
                        case 3:
                            AddConnection(islandsData[y][0], y, "3 01");
                            AddConnection(islandsData[y][1], y, "3 1");
                            AddConnection(islandsData[y][2], y, "3 12");
                            continue;
                    }
                continue;
            }
        }
    
        int count = islands[height - 1].Count;
        int index = height - 1;
        
        switch (count)
        {
            case 2:
                AddConnection(islandsData[index][0], index, "1 0");
                AddConnection(islandsData[index][1], index, "1 0");
                break;
            case 3:
                AddConnection(islandsData[index][0], index, "1 0");
                AddConnection(islandsData[index][1], index, "1 0");
                AddConnection(islandsData[index][2], index, "1 0");
                break;
        }
        
    }

    public Dictionary<string, List<int>> connetionTypes => CreateConectionTypes();
    
    private void AddConnection(IslandData islandData, int index, string key)
    {
        foreach (int connectionTypeIndex in connetionTypes[key])
        {
            islandData.connections.Add(islandsData[index + 1][connectionTypeIndex]);
        }
    }
    
    private Dictionary<string, List<int>> CreateConectionTypes()
    {
        Dictionary<string, List<int>> connetionTypes = new Dictionary<string, List<int>>();
        
        //1
        connetionTypes.Add("1 0", new List<int> {0});
        connetionTypes.Add("1 1", new List<int> {1});
        connetionTypes.Add("1 2", new List<int> {2});
        
        //2
        connetionTypes.Add("2 0", new List<int> {0});
        connetionTypes.Add("2 1", new List<int> {1});
        connetionTypes.Add("2 01", new List<int> {0, 1});

        //3
        connetionTypes.Add("3 0", new List<int> {0});
        connetionTypes.Add("3 1", new List<int> {1});
        connetionTypes.Add("3 2", new List<int> {2});
        connetionTypes.Add("3 01", new List<int> {0, 1});
        connetionTypes.Add("3 12", new List<int> {1, 2});

        return connetionTypes;
    }
}

public struct IslandData
{
    public string islandObjectName;
    public string islandName;
    public Sprite islandMapSprite;
    public Vector3 islandPosition;

    public List<IslandData> connections;
    
    public static bool operator ==(IslandData value1, IslandData value2)
    {
        return value1.islandName == value2.islandName &&
               value1.islandObjectName == value2.islandObjectName && 
               value1.islandMapSprite == value2.islandMapSprite && 
               value1.islandPosition == value2.islandPosition;
    }

    public static bool operator !=(IslandData value1, IslandData value2)
    {
        return value1.islandName != value2.islandName ||
               value1.islandObjectName != value2.islandObjectName ||
               value1.islandMapSprite != value2.islandMapSprite ||
               value1.islandPosition != value2.islandPosition;
    }
    
    public override bool Equals(object obj)
    {
        return obj is IslandData other && this == other;
    }
    
    public override int GetHashCode()
    {
        return HashCode.Combine(
            islandName,
            islandObjectName,
            islandMapSprite,
            islandPosition
        );
    }
        
}
