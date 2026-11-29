using System.Linq;
using UnityEngine;

public class MapHandlerLoadback : MonoBehaviour
{
    [SerializeField] private MapHandler _mapHandler;
    [SerializeField] private float time;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _mapHandler = FindFirstObjectByType<MapHandler>();
    }

    public void LoadBack()
    {
        _mapHandler.LoadbackMap();
    }
    
    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        
        if (time > 3)
        {
            _mapHandler.LoadbackMap();
        }
    }
}
