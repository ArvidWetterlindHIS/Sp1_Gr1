    using UnityEngine;

public class EnemyHandler : MonoBehaviour
{
    [SerializeField] private Sprite EnemySprite;
    [SerializeField] private string enemyObjectName = "Enemy";
    [SerializeField] private string enemyName = "Skeleton";
    [SerializeField] private Vector3 enemyPosition;
    [SerializeField] private int enemyDamage = 1;
    [SerializeField] private int enemyMaxHealth = 5;
    [SerializeField] private int enemyHealth = 5;
    void Start()
    {
        int enemyAmount = Random.Range(1, 3);
        for (int i = 0; i < enemyAmount; i++)
        {
            Vector3 spawnPosition = enemyPosition + new Vector3(i * 20f, 0, 0);
            Enemy.CreateEnemy(
                enemyObjectName,
                enemyName,
                EnemySprite,
                spawnPosition,
                enemyDamage,
                enemyMaxHealth, 
                enemyHealth
                );
        }
    }
    
}
