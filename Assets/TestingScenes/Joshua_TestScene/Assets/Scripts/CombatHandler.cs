using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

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

    private List<Enemy> _enemies = new List<Enemy>();
    private Player _player;

    public static int enemyAmount;
    
    private void Start()
    {
         _player = Actor.CreateActor<Player>(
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
        Animator playerAnimator = _player.gameObject.AddComponent<Animator>();
        playerAnimator.runtimeAnimatorController = playerAnimationController;
        
        enemyAmount = Random.Range(1, 4);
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
            
            _enemies.Add(enemy);
            
            Animator animator = enemy.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = enemyAnimationController;
        }
    }

    private void Update()
    {
         StartCoroutine(TurnRoutine());
    }

    private int turn = 0;

    private IEnumerator TurnRoutine()
    {
        //yield return StartCoroutine(EarlyItemActions());

        yield return StartCoroutine(PlayerAction());

        EnemyActions();

        //yield return StartCoroutine(LateItemActions());
        Debug.Log($"Turn: {turn++}");
    }

    private IEnumerator EarlyItemActions()
    {
        List<Item> items = _player.inventory.Where(c => c.GetItemType() == ItemType.EarlyActionItem).ToList();

        foreach (Item item in items)
        {
            TargetType targetType = item.GetTargetType();

            if (targetType == TargetType.Random)
            {
                item.ItemAction(_player, Item.RandomTarget(_enemies.Cast<Actor>().ToList()));
            }
            else if (targetType == TargetType.Pick)
            {
                Actor selectedTarget = null;

                yield return StartCoroutine(_player.Target(target => selectedTarget = target));

                item.ItemAction(_player, selectedTarget);
            }
            else if (targetType == TargetType.Player)
            {
                item.ItemAction(_player, _player);
            }
        }
    }

    private IEnumerator LateItemActions()
    {
        List<Item> lateItemActionsItems = _player.inventory.Where(c => c.GetItemType() == ItemType.LateActionItem).ToList();
        foreach (Item item in lateItemActionsItems)
        {
            TargetType targetType = item.GetTargetType();
            
            if (targetType == TargetType.Random)
            {
                item.ItemAction(_player, Item.RandomTarget(_enemies.Cast<Actor>().ToList()));
            }
            else if (targetType == TargetType.Pick)
            {
                Actor selectedTarget = null;

                yield return StartCoroutine(_player.Target(target => selectedTarget = target));

                item.ItemAction(_player, selectedTarget);
            }
            else if (targetType == TargetType.Player)
            {
                item.ItemAction(_player, _player);
            }
        }
    }

    private IEnumerator  PlayerAction()
    {
        Actor selectedTarget = null;

        yield return StartCoroutine(_player.Target(target => selectedTarget = target));

        Enemy enemy = (Enemy)selectedTarget;
        enemy.EnemyDamaged(_player.Damage, selectedTarget);
    }

    private void EnemyActions()
    {
        foreach (Enemy enemy in _enemies)
        {
            _player.PlayerDamaged(enemy.Damage);
        }
    }
}