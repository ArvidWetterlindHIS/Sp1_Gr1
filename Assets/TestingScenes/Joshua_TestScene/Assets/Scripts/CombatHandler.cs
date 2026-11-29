using TMPro;
using UnityEngine;

public class CombatHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthTextPrefab;
    [SerializeField] private Canvas actorCanvas;
    
    [Header("Player")]
    [SerializeField] private string playerObjectName = "Player";
    [SerializeField] private string playerName = "Scab";
    [SerializeField] private Sprite playerSprite;
    [SerializeField] private Vector3 playerPosition;
    [SerializeField] private int playerDamage = 3;
    [SerializeField] private int playerMaxHealth = 20;
    [SerializeField] private int playerHealth = 20;
    
    [Header("Enemies")] 
    [SerializeField] private Sprite EnemySprite;
    [SerializeField] private string enemyObjectName = "Enemy";
    [SerializeField] private string enemyName = "Skeleton";
    [SerializeField] private Vector3 enemyPosition;
    [SerializeField] private int enemyDamage = 1;
    [SerializeField] private int enemyMaxHealth = 5;
    [SerializeField] private int enemyHealth = 5;
    private void Start()
    {
        Actor.CreateActor<Player>(
            playerObjectName,
            playerName,
            playerSprite,
            playerPosition,
            healthTextPrefab,
            actorCanvas,
            playerDamage,
            playerMaxHealth,
            playerHealth
        );
        
        int enemyAmount = Random.Range(1, 3);
        for (int i = 0; i <= enemyAmount; i++)
        {
            Vector3 spawnPosition = enemyPosition + new Vector3(i * 3, 0, 0);
            Enemy.CreateActor<Enemy>(
                enemyObjectName,
                enemyName,
                EnemySprite,
                spawnPosition,
                healthTextPrefab,
                actorCanvas,
                enemyDamage,
                enemyMaxHealth, 
                enemyHealth
            );
        }
    }
    
}