using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class MapHandler : MonoBehaviour
{
    public static event Action<float> SetCamera;  
    
    private const int Height = 10, Width = 3; 
    private const float MinPosX = -11f, MaxPosX = 11f, PosY = 5f, PosZ = 0f;

    private bool _createdHighlight = false;
    
    private Dictionary<string, List<int>> ConnetionTypes => CreateConectionTypes();
    private readonly List<List<IslandData>> _islandsData = new List<List<IslandData>>();
    private List<List<Island>> _islands = new List<List<Island>>();
    private readonly List<IslandData> _visitedIslands = new List<IslandData>();
    
    private List<string> _islandNames;
    private List<Sprite> _islandSprites = new List<Sprite>();

    private List<string> _eventIslandForestNames;
    private List<string> _eventIslandMountainsNames;
    private List<string> _eventIslandTownNames;
    private List<string> _eventIslandVolcanoNames;

    private const string MapSceneName = "Map";

    private IslandData _currentIsland;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);

        _islandSprites.Add(AssetHelper.GetAssets<Sprite>("Island Forest").FirstOrDefault());
        _islandSprites.Add(AssetHelper.GetAssets<Sprite>("Island Mountains").FirstOrDefault());
        _islandSprites.Add(AssetHelper.GetAssets<Sprite>("Island town").FirstOrDefault());
        _islandSprites.Add(AssetHelper.GetAssets<Sprite>("Island volcano").FirstOrDefault());

        _eventIslandForestNames = AssetHelper.GetScenes("IslandForest_Event");
        _eventIslandMountainsNames = AssetHelper.GetScenes("IslandMountains_Event");
        _eventIslandTownNames = AssetHelper.GetScenes("IslandTown_Event");
        _eventIslandVolcanoNames = AssetHelper.GetScenes("IslandVolcano_Event");
        
        CreateIslandData(height: Height, width: Width, minPosX: MinPosX, maxPosX: MaxPosX, posY: PosY, posZ: PosZ);
        CreateIslandsFromData();
        
        _visitedIslands.Add(_islands[0][0].GetData());
        ShowPath();
        
        CreateIslandTypeIndicator();
        
        HideUnreachableIsland();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mousePosition);

        if (hit != null)
        {
            Island island = hit.GetComponent<Island>();
            
            if (island == null)
                return;
            
            if (_currentIsland.Connections.Contains(island.GetData()))
                HighlightIsland(island);
            
            if (!Mouse.current.leftButton.wasPressedThisFrame)
                return;

            if (!IsAllowedToMoveToIsland(island.GetData()))
            {
                Debug.Log($"Can't move to {island.name} because there are no valid connections to it from {_currentIsland.IslandObjectName}");
                return;
            }

            _createdHighlight = false;
            SetCurrentIsland(island);
            _visitedIslands.Add(island.GetData());
            island.LoadScene();
        }

        _createdHighlight = false;
        Destroy(GameObject.Find("IslandHighlight"));
    }

    private void HideUnreachableIsland()
    {
        ResetColors();

        foreach (List<Island> islands in _islands)
        {
            foreach (Island island in islands)
            {
                IslandData islandData = island.GetData();
                if (islandData == _currentIsland)
                    continue;
                
                if (_visitedIslands.Contains(islandData))
                    continue;
                
                if (!_currentIsland.Connections.Contains(island.GetData()))
                {
                    island.SetColor(new Color(0.4f, 0.4f, 0.4f));
                }
            }
        }
    }

    private void HighlightIsland(Island island)
    {
        if (_createdHighlight)
            return;
        
        GameObject islandHighlightObject = new GameObject("IslandHighlight");
        var renderer = islandHighlightObject.AddComponent<SpriteRenderer>();

        List<Material> materials = AssetHelper.GetAssets<Material>("WhiteShaderMaterial");
            
        renderer.sprite = island.GetSprite();
        renderer.material = materials.FirstOrDefault();
            
        islandHighlightObject.transform.position = island.transform.position + Vector3.forward;
        islandHighlightObject.transform.localScale *= 1.1f;

        _createdHighlight = true;
    }

    private void ResetColors()
    {
        foreach (List<Island> islands in _islands)
        {
            foreach (Island island in islands)
            {
                island.ResetColor();
            }
        }
    }

    private void ShowPath()
    {
        foreach (IslandData islandData in _visitedIslands)
        {
            GameObject xSpot = new GameObject("XMarksTheSpot");
            xSpot.AddComponent<SpriteRenderer>();

            List<Sprite> sprites = AssetHelper.GetAssets<Sprite>("X_marks_the_spot");

            xSpot.GetComponent<SpriteRenderer>().sprite = sprites.FirstOrDefault();
            Vector3 islandPosition = islandData.IslandPosition;
            xSpot.transform.position = new Vector3(islandPosition.x, islandPosition.y, islandPosition.z - 1);
        }
    }

    public void LoadbackMap()
    {
        if (SceneHelper.CheckSceneExists(MapSceneName))
        {
            StartCoroutine(LoadbackMapCoroutine());
        } 
    }

    private IEnumerator LoadbackMapCoroutine()
    {
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(MapSceneName);
        
        yield return new WaitUntil(() => loadOperation.isDone);
        
        CreateIslandsFromData();

        List<IslandData> nextMapYLevel = new List<IslandData>();
        for (int i = 0; i < _islandsData.Count; i++)
        {
            if (_islandsData[i].Contains(_currentIsland))
                nextMapYLevel = _islandsData[Math.Clamp(i + 1, 0, _islandsData.Count - 1)];
        }
        
        SetCamera?.Invoke(nextMapYLevel.FirstOrDefault().IslandPosition.y);
        
        ShowPath();
        
        CreateIslandTypeIndicator();
        
        HideUnreachableIsland();
    }

    private void SetCurrentIsland(Island island) { _currentIsland = island.GetData(); _currentIsland.IslandObjectName = island.name; }
    private void SetCurrentIsland(IslandData island) { _currentIsland = island; }

    private bool IsAllowedToMoveToIsland(IslandData islandData)
    {
        for (int i = 0; i < _currentIsland.Connections.Count; i++)
        {
            if (_currentIsland.Connections[i] == islandData)
                return true;
        }
        
        return false;
    }

    private void CreateIslandData(int height, int width, float minPosX, float maxPosX, float posY, float posZ)
    {
        LocationType startLocationType = (LocationType)Random.Range(0, 4);
        
        IslandData startIslandData = new IslandData()
        {
            IslandObjectName = "Island00",
            IslandMapSprite = _islandSprites[(int)startLocationType],
            IslandPosition = new Vector3(0, 0, posZ),
            Connections = new List<IslandData>(),
            IslandType = (IslandType)Random.Range(0, 3),
            LocationType = startLocationType
        };
        
        startIslandData.SetSceneToLoad(startIslandData.IslandType, startIslandData.LocationType, new List<List<string>>() { _eventIslandForestNames, _eventIslandMountainsNames, _eventIslandTownNames, _eventIslandVolcanoNames });
        
        _islandsData.Add(new List<IslandData>());
        _islandsData[0].Add(startIslandData);
        
        SetCurrentIsland(startIslandData);
        
        for (int y = 1; y < height; y++)
        {
            _islandsData.Add(new List<IslandData>());
            int islandCount = Random.Range(2, width + 1);
            for (int x = 0; x < islandCount; x++)
            {
                LocationType locationType = (LocationType)Random.Range(0, 4);
                
                IslandData islandData = new IslandData()
                {
                    IslandObjectName = $"Island{y}{x}",
                    IslandMapSprite = _islandSprites[(int)locationType],
                    IslandPosition = new Vector3(CreateIslandXPos(x, islandCount, minPosX, maxPosX), y * posY, posZ),
                    Connections = new List<IslandData>(),
                    IslandType = (IslandType)Random.Range(0, 3),
                    LocationType = locationType
                };
                
                islandData.SetSceneToLoad(islandData.IslandType, islandData.LocationType, new List<List<string>>() { _eventIslandForestNames, _eventIslandMountainsNames, _eventIslandTownNames, _eventIslandVolcanoNames });
                
                _islandsData[y].Add(islandData);
            }
        }
        
        LocationType endLocationType = (LocationType)Random.Range(0, 4);
        
        IslandData endIslandData = new IslandData()
        {
            IslandObjectName = $"Island{height}0",
            IslandMapSprite = _islandSprites[(int)endLocationType],
            IslandPosition = new Vector3(0, height * posY, posZ),
            Connections = new List<IslandData>(),
            IslandType = (IslandType)Random.Range(0, 3),
            LocationType = endLocationType
        };
        
        endIslandData.SetSceneToLoad(endIslandData.IslandType, endIslandData.LocationType, new List<List<string>>() { _eventIslandForestNames, _eventIslandMountainsNames, _eventIslandTownNames, _eventIslandVolcanoNames });
        
        _islandsData.Add(new List<IslandData>());
        _islandsData[height].Add(endIslandData);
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
        _islands = new List<List<Island>>();
        
        for (int y = 0; y < _islandsData.Count; y++)
        {
            _islands.Add(new List<Island>());
            for (int x = 0; x < _islandsData[y].Count; x++)
            {
                _islands[y].Add(Island.CreateIsland($"Island{y}{x}", _islandsData[y][x]));
            }
        }

        bool hasConections = _islandsData.Any(c => c.Any(d => d.Connections.Count > 0));
        
        if (!hasConections) 
            SetConnections(Height);
        
        CreateConnectionsFromData();
    }
    
    private void CreateConnectionsFromData()
    {
        for (int y = 0; y < _islandsData.Count; y++)
        {
            for (int x = 0; x < _islandsData[y].Count; x++)
            {
                List<IslandData> datas = new List<IslandData>();
                foreach (IslandData islandData in _islandsData[y][x].Connections)
                {
                    datas.Add(islandData);
                }
                
                _islands[y][x].connections = datas;
                
                if (_islands[y][x].GetData() == _currentIsland)
                    _islands[y][x].DrawConnections(2, _visitedIslands, true);
                else
                    _islands[y][x].DrawConnections(2, _visitedIslands);
            }
        }
    }

    private void CreateIslandTypeIndicator()
    {
        for (int y = 0; y < _islandsData.Count; y++)
        {
            for (int x = 0; x < _islandsData[y].Count; x++)
            {
                GameObject indicatorObject = new GameObject("Indicator");
                indicatorObject.transform.position = _islandsData[y][x].IslandPosition + Vector3.back;
                
                SpriteRenderer sprite = indicatorObject.AddComponent<SpriteRenderer>();
                if (_visitedIslands.Contains(_islandsData[y][x]))
                    continue;
                switch (_islandsData[y][x].IslandType)
                {
                    case IslandType.Combat:
                        sprite.sprite = AssetHelper.GetAssets<Sprite>("Combat icon").FirstOrDefault();
                        break;
                    case IslandType.Event:
                        sprite.sprite = AssetHelper.GetAssets<Sprite>("Chest icon").FirstOrDefault();
                        break;
                    case IslandType.Random:
                        sprite.sprite = AssetHelper.GetAssets<Sprite>("Questionmark icon").FirstOrDefault();
                        break;
                }
            }
        }
    }
        
    private void SetConnections(int height)
    {
        int startCount = _islands[1].Count;
        
        switch (startCount)
        {
            case 2:
                AddConnection(_islandsData[0][0], 0, "1 0");
                AddConnection(_islandsData[0][0], 0, "1 1");
                break;
            case 3:
                AddConnection(_islandsData[0][0], 0, "1 0");
                AddConnection(_islandsData[0][0], 0, "1 1");
                AddConnection(_islandsData[0][0], 0, "1 2");
                break;
        }
        
        for (int y = 1; y < _islands.Count - 1; y++)
        {
            int bottomCount = _islands[y].Count;
            int topCount = _islands[y + 1].Count;
            switch (bottomCount)
            {
                case 2:
                    switch (topCount)
                    {
                        case 2:
                            SetConecntions2x2(y);
                            continue;
                        case 3:
                            SetConecntions2x3(y);
                            continue;
                    }
                continue;
                case 3:
                    switch (topCount)
                    {
                        case 2:
                            SetConecntions3x2(y);
                            continue;
                        case 3:
                            SetConecntions3x3(y);
                            continue;
                    }
                continue;
            }
        }
        int count = _islands[height - 1].Count;
        int index = height - 1;
        
        switch (count)
        {
            case 2:
                AddConnection(_islandsData[index][0], index, "1 0");
                AddConnection(_islandsData[index][1], index, "1 0");
                break;
            case 3:
                AddConnection(_islandsData[index][0], index, "1 0");
                AddConnection(_islandsData[index][1], index, "1 0");
                AddConnection(_islandsData[index][2], index, "1 0");
                break;
        }
        
    }
    
    private void AddConnection(IslandData islandData, int index, string key)
    {
        foreach (int connectionTypeIndex in ConnetionTypes[key])
        {
            islandData.Connections.Add(_islandsData[index + 1][connectionTypeIndex]);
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
        connetionTypes.Add("3 123", new List<int> {0, 1, 2});

        return connetionTypes;
    }
    
    private void SetConecntions2x2(int y)
    {
        switch (Random.Range(1, 4))
        {
            case 1:
                AddConnection(_islandsData[y][0], y, "2 0");
                AddConnection(_islandsData[y][1], y, "2 1");
                break;
            case 2:
                AddConnection(_islandsData[y][0], y, "2 0");
                AddConnection(_islandsData[y][0], y, "2 1");
                AddConnection(_islandsData[y][1], y, "2 1");
                break;
            case 3:
                AddConnection(_islandsData[y][0], y, "2 0");
                AddConnection(_islandsData[y][1], y, "2 0");
                AddConnection(_islandsData[y][1], y, "2 1");
                break;
        }
    }
    
    private void SetConecntions2x3(int y)
    {
        switch (Random.Range(1, 4))
        {
            case 1:
                AddConnection(_islandsData[y][0], y, "3 01");
                AddConnection(_islandsData[y][1], y, "3 12");
                break;
            case 2:
                AddConnection(_islandsData[y][0], y, "3 0");
                AddConnection(_islandsData[y][1], y, "3 12");
                break;
            case 3:
                AddConnection(_islandsData[y][0], y, "3 01");
                AddConnection(_islandsData[y][1], y, "3 2");
                break;
        }
    }
    
    private void SetConecntions3x2(int y)
    {
        switch (Random.Range(1, 4))
        {
            case 1:
                AddConnection(_islandsData[y][0], y, "2 0");
                AddConnection(_islandsData[y][1], y, "2 01");
                AddConnection(_islandsData[y][2], y, "2 1");
                break;
            case 2:
                AddConnection(_islandsData[y][0], y, "2 01");
                AddConnection(_islandsData[y][1], y, "2 1");
                AddConnection(_islandsData[y][2], y, "2 1");
                break;
            case 3:
                AddConnection(_islandsData[y][0], y, "2 0");
                AddConnection(_islandsData[y][1], y, "2 0");
                AddConnection(_islandsData[y][2], y, "2 01");
                break;
        }
    }
    
    private void SetConecntions3x3(int y)
    {
        switch (Random.Range(1, 5))
        {
            case 1:
                AddConnection(_islandsData[y][0], y, "3 01");
                AddConnection(_islandsData[y][1], y, "3 1");
                AddConnection(_islandsData[y][2], y, "3 12");
                break;
            case 2:
                AddConnection(_islandsData[y][0], y, "3 0");
                AddConnection(_islandsData[y][1], y, "3 01");
                AddConnection(_islandsData[y][2], y, "3 12");
                break;
            case 3:
                AddConnection(_islandsData[y][0], y, "3 01");
                AddConnection(_islandsData[y][1], y, "3 12");
                AddConnection(_islandsData[y][2], y, "3 2");
                break;
            case 4:
                AddConnection(_islandsData[y][0], y, "3 0");
                AddConnection(_islandsData[y][1], y, "3 123");
                AddConnection(_islandsData[y][2], y, "3 2");
                break;
        }
    }
}
