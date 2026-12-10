using UnityEngine;

public class MapHandlerLoadback : MonoBehaviour
{
    [SerializeField] private MapHandler _mapHandler;
    [SerializeField] private float time;
    [SerializeField] private float maxTime;
    [SerializeField] private bool useTimeThing = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _mapHandler = FindFirstObjectByType<MapHandler>();
    }

    void OnEnable()
    {
        Combat.onCombatEnd += LoadBack;
        CombatHandler.LoadBack += LoadBack;
    }

    void OnDisable()
    {
        Combat.onCombatEnd -= LoadBack;
        CombatHandler.LoadBack -= LoadBack;
    }
    
    private void LoadBack()
    {
        _mapHandler.LoadbackMap();
    }
    
    // Update is called once per frame
    void Update()
    {
        if (!useTimeThing)
            return;
        
        time += Time.deltaTime;
        
        if (time > maxTime)
        {
            _mapHandler.LoadbackMap();
        }
    }
}
