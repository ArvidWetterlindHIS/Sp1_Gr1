using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] private Button playerItemButton;
    [SerializeField] private RuntimeAnimatorController playerAnimationController;
    
    [Header("Enemies")] 
    [SerializeField] private string enemyObjectName = "Enemy";
    [SerializeField] private string enemyName = "Skeleton";
    [SerializeField] public Sprite enemySprite;
    [SerializeField] private Vector3 enemyPosition;
    [SerializeField] private int enemyDamage = 1;
    [SerializeField] private int enemyMaxHealth = 5;
    [SerializeField] private int enemyHealth = 5;
    [SerializeField] private Button enemyDamageButton;
    [SerializeField] private RuntimeAnimatorController enemyAnimationController;

    public static int enemyAmount;

    
    
    private void Start()
    {
        Debug.Log("Health Text Prefab: " + healthTextPrefab);
        Debug.Log("Actor Canvas: " + actorCanvas);
        Debug.Log("Player Item Button: " + playerItemButton);
        Player player = Actor.CreateActor<Player>(
            playerObjectName,
            playerName,
            playerSprite,
            playerPosition,
            healthTextPrefab,
            actorCanvas,
            playerItemButton,
            playerDamage,
            playerMaxHealth,
            playerHealth
        );
        Animator playerAnimator = player.gameObject.AddComponent<Animator>();
        playerAnimator.runtimeAnimatorController = playerAnimationController;
        
        enemyAmount = Random.Range(1, 3);
        for (int i = 0; i < enemyAmount; i++)
        {
            Vector3 spawnPosition = enemyPosition + new Vector3(i * 3, 0, 0);
            Enemy enemy = Enemy.CreateActor<Enemy>(
                enemyObjectName,
                enemyName,
                enemySprite,
                spawnPosition,
                healthTextPrefab,
                actorCanvas,
                enemyDamageButton,
                enemyDamage,
                enemyMaxHealth, 
                enemyHealth
            );
            Animator animator = enemy.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = enemyAnimationController;
        }
    }
    
}