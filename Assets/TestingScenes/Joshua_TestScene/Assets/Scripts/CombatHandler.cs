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
    private PlayerData _playerDataWithoutItems;

    public static event Action LoadBack;

    [SerializeField] private TextMeshProUGUI healthTextPrefab;
    [SerializeField] private Canvas actorCanvas;

    // [SerializeField] private string playerObjectName = "Player";
    //[SerializeField] private string playerName = "Scab";
    [Header("Player")]
    [SerializeField] private Sprite playerSprite;
    [SerializeField] private Vector3 playerPosition;
    [SerializeField] public AudioClip PlayerHit;
    [SerializeField] public AudioClip PlayerSlash;
    [SerializeField] public AudioClip PlayerShoot;
    
    [Header("Attack")] 
    [SerializeField] private int playerNeutralAttack = 2;
    [SerializeField] private int playerShootAttack = 4;
    [SerializeField] private int playerSlashAttack = 3;
    
    [Header("Hp")] 
    [SerializeField] private int playerMaxHp = 20;
    [SerializeField] private int playerHp = 20;
    
    [Header("Accuracy")] 
    [SerializeField] private int playerNeutralAccuracy = 100;
    [SerializeField] private int playerShootAccuracy = 75;
    [SerializeField] private int playerSlashAccuracy = 95;
    
    [Header("Other")] 
    [SerializeField] private RuntimeAnimatorController playerAnimationController;
    private Vector2 playerColliderOffset = new Vector2(-1.9f, -1.5f);
    private Vector2 playerColliderSize = new Vector2(6f, 7f);
    [SerializeField] public AudioClip attackMiss;

    [Header("Enemies")] 
    [SerializeField] private string enemyObjectName = "Enemy";
    [SerializeField] private string enemyName = "Skeleton";
    [SerializeField] public Sprite enemySprite;
    [SerializeField] private Vector3 enemyPosition;
    [SerializeField] private int enemyDamage = 1;
    [SerializeField] private int enemyMaxHealth = 5;
    [SerializeField] private int enemyHealth = 5;
    [SerializeField] private int enemyAccuracy = 80;
    [SerializeField] private RuntimeAnimatorController enemyAnimationController;
    [SerializeField] private Vector2 enemyOffset = new Vector2(0, -0.75f);
    [SerializeField] private Vector2 enemySize = new Vector2(1.75f, 6);
    [SerializeField] public AudioClip enemyHit;
    [SerializeField] public AudioClip enemyAttack;

    private List<Enemy> _enemies = new List<Enemy>();
    private Player _player;

    private static int _enemyAmount;
    private int _turn = 0;
    
    private bool _isTurnRunning = false;

    private void Start()
    {
        PlayerData playerData = PlayerHandler.GetData();
        if (playerData == null)
        {
            Debug.Log("Create New PlayerData");
            playerData = new PlayerData()
            {
                Stats = new Stats(playerMaxHp, 
                    playerHp, 
                    playerNeutralAttack, 
                    playerSlashAttack, 
                    playerShootAttack, 
                    playerNeutralAccuracy,
                    playerSlashAccuracy,
                    playerShootAccuracy),
                Inventory = new List<ItemData>(),
                Name = "Scab"
            };
        }

        _player = PlayerHandler.CreatePlayerFromData(playerData);
        _playerDataWithoutItems = PlayerData.PlayerDataFromPlayer(_player);

        //Temp Item.
        // ItemData testItemData = ItemHandler.Items["Shoddy_Armour"];
        //
        // if (!_player.inventory.Any(item => item.Data == testItemData))
        // {
        //     _player.inventory.Add(Item.CreateItemFromItemData(testItemData));
        // }

        foreach (Item item in _player.inventory.Where(c => c.GetItemType() == ItemType.StatItem))
        {
            Debug.Log($"Add the stats from: {item.name}");
            item.AddStats(_player);
        }
        
        _player.UpdateHealthText();

        _enemyAmount = Random.Range(1, 4);
        for (int i = 0; i < _enemyAmount; i++)
        {
            Vector3 spawnPosition = enemyPosition + new Vector3(i * 3, 0, 0);
            Enemy enemy = Enemy.CreateActor<Enemy>(
                enemyObjectName,
                enemyName,
                enemySprite,
                spawnPosition,
                healthTextPrefab,
                actorCanvas,
                new List<DamageType>() {},
                enemyDamage,
                1,
                1,
                enemyMaxHealth,
                enemyHealth,
                enemyAccuracy,
                default,
                default
            );

            enemy.boxCollider2D.size = enemySize;
            enemy.boxCollider2D.offset = enemyOffset;

            _enemies.Add(enemy);

            Animator animator = enemy.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = enemyAnimationController;
        }
    }

    private void StartTurnRoutine()
    {
        if (_isTurnRunning)
            return;

        StartCoroutine(TurnRoutine());
    }

    private void Update()
    {
        StartTurnRoutine();

        List<Enemy> aliveEnemies = _enemies.Where(c => c.Health > 0).ToList();
        if (aliveEnemies.Count <= 0)
        {
            _playerDataWithoutItems.Stats.SetHp(_player.Stats.Hp);
            PlayerHandler.SetPlayerData(_playerDataWithoutItems);

            LoadBack?.Invoke();
        }
    }

    private IEnumerator TurnRoutine()
    {
        _isTurnRunning = true;

        yield return StartCoroutine(EarlyItemActions());

        yield return StartCoroutine(PlayerAction());

        yield return StartCoroutine(EnemyActions());

        yield return StartCoroutine(LateItemActions());

        Debug.Log($"Turn: {_turn++}");

        _isTurnRunning = false;
    }

    private IEnumerator EarlyItemActions()
    {
        GameObject shootObject = GameObject.Find("ShootButton");
        GameObject slashObject = GameObject.Find("SlashButton");
        
        slashObject.transform.localPosition = new Vector3(-100, -700, 0);
        shootObject.transform.localPosition = new Vector3(100, -700, 0);
        
        List<Item> items = _player.inventory.Where(c => c.GetItemType() == ItemType.EarlyActionItem).ToList();
        foreach (Item item in items)
        {
            TargetType targetType = item.GetTargetType();

            if (targetType == TargetType.Random)
            {
                item.ItemAction(item.Data, _player, Item.RandomTarget(_enemies.Cast<Actor>().ToList()));
            }
            else if (targetType == TargetType.Pick)
            {
                Actor selectedTarget = null;

                yield return StartCoroutine(CombatHelper.Target(item.name, target => selectedTarget = target));

                if (selectedTarget != null)
                    item.ItemAction(item.Data, _player, selectedTarget);
            }
            else if (targetType == TargetType.Player)
            {
                item.ItemAction(item.Data, _player, _player);
            }
        }
    }

    private IEnumerator LateItemActions()
    {
        GameObject shootObject = GameObject.Find("ShootButton");
        GameObject slashObject = GameObject.Find("SlashButton");
        
        slashObject.transform.localPosition = new Vector3(-100, -700, 0);
        shootObject.transform.localPosition = new Vector3(100, -700, 0);
        
        List<Item> lateItemActionsItems = _player.inventory.Where(c => c.GetItemType() == ItemType.LateActionItem).ToList();
        foreach (Item item in lateItemActionsItems)
        {
            TargetType targetType = item.GetTargetType();

            if (targetType == TargetType.Random)
            {
                item.ItemAction(item.Data, _player, Item.RandomTarget(_enemies.Cast<Actor>().ToList()));
            }
            else if (targetType == TargetType.Pick)
            {
                Actor selectedTarget = null;

                yield return StartCoroutine(CombatHelper.Target(item.name, target => selectedTarget = target));

                if (selectedTarget != null)
                    item.ItemAction(item.Data, _player, selectedTarget);
            }
            else if (targetType == TargetType.Player)
            {
                item.ItemAction(item.Data, _player, _player);
            }
        }
    }

    private IEnumerator PlayerAction()
    {
        DamageType selectedButtonType = DamageType.None;
        Actor selectedTarget = null;
        
        GameObject slashObject = GameObject.Find("SlashButton");
        slashObject.transform.localPosition = new Vector3(-100, -500, 0);
        
        Button slashButton = slashObject.GetComponent<Button>();
        slashButton.onClick.AddListener(() => selectedButtonType = DamageType.Slash);
        
        GameObject shootObject = GameObject.Find("ShootButton");
        shootObject.transform.localPosition = new Vector3(100, -500, 0);
        
        Button shootButton = shootObject.GetComponent<Button>();
        shootButton.onClick.AddListener(() => selectedButtonType = DamageType.Shoot);
        
        while (selectedButtonType == DamageType.None)
            yield return null;
        
        slashObject.transform.localPosition = new Vector3(-100, -700, 0);
        shootObject.transform.localPosition = new Vector3(100, -700, 0);
        
        yield return StartCoroutine(CombatHelper.Target(_player.Name, target => selectedTarget = target));

        if (selectedTarget != null)
        {
            Enemy enemy = (Enemy)selectedTarget;

            switch (selectedButtonType)
            {
                case DamageType.Slash:
                    Debug.Log("Slash Attack");
                    _player.TypeAttack(_player.Stats.SlashAttack, enemy, DamageType.Slash);
                    break;
                case DamageType.Shoot:
                    Debug.Log("Shoot Attack");
                    _player.TypeAttack(_player.Stats.ShootAttack, enemy, DamageType.Shoot);
                    break;
                default:
                    _player.AttackEnemy(_player.Stats.NeutralAttack, enemy);
                    break;
            }
        }
    }

    private IEnumerator EnemyActions()
    {
        yield return StartCoroutine(Enemy.AttackPlayer(_player));
    }
}