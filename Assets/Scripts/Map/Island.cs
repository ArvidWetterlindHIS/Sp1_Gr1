using System.Collections.Generic;
using System.Linq;
using UnityEngine;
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
        conectionRenderer = gameObject.AddComponent<LineRenderer>();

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
        
        island.Initialize(islandData.IslandName, islandData.IslandMapSprite, islandData.IslandPosition);
        return island;
    }

    public IslandData GetData()
    {
        return new IslandData()
        {
            IslandObjectName = gameObject.name,
            IslandName = islandName, 
            IslandMapSprite = islandMapSprite, 
            IslandPosition = transform.position,
            Connections = connections
        };
    }
    
    public void DrawConnections()
    {
        List<Material> materials = AssetHelper.GetAssets<Material>("DashLine t:Material");
        Material dashMaterial = materials.FirstOrDefault();
        
        //conectionRenderer.positionCount = connections.Count * 2;
        //conectionRenderer.textureMode = LineTextureMode.Tile;

        Vector3 start = new Vector3(transform.position.x, transform.position.y - 0.5f, transform.position.z + 1);
        foreach (var connection in connections)
        {
            GameObject lineObject = new GameObject("ConnectionLine");

            lineObject.transform.SetParent(transform);

            LineRenderer line = lineObject.AddComponent<LineRenderer>();

            line.material = dashMaterial;
            line.positionCount = 2;
            line.textureMode = LineTextureMode.Tile;

            line.SetPosition(0, start);

            line.SetPosition(1, new Vector3(connection.IslandPosition.x, connection.IslandPosition.y - 0.5f, connection.IslandPosition.z + 1));
        }
        
        /*
        for (int i = 0; i < connections.Count; i++)
        {
            conectionRenderer.SetPosition(i * 2, new Vector3(transform.position.x, transform.position.y - 0.5f, transform.position.z + 1));
            conectionRenderer.SetPosition(i * 2 + 1, new Vector3(connections[i].IslandPosition.x, connections[i].IslandPosition.y -0.5f, connections[i].IslandPosition.z + 1));
        }
        */
    }
    
    public void LoadScene()
    {
        if (SceneHelper.CheckSceneExists(islandName))
            SceneManager.LoadScene(islandName);
    }

    public void SetColor(Color color)
    {
        islandRenderer.color = color;
    }

    public void ResetColor()
    {
        islandRenderer.color = new Color(1, 1, 1);
    }
}

