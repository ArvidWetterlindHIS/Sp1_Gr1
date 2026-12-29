using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHandler : MonoBehaviour
{
    [Header("Player")] [SerializeField] private Sprite playerSprite;    
    [SerializeField] private Vector3 playerPosition;
    
    [Header("Attack")] [SerializeField] private int playerNeutralAttack = 2;
    [SerializeField] private int playerShootAttack = 4;
    [SerializeField] private int playerSlashAttack = 3;
    
    [Header("Hp")] [SerializeField] private int playerMaxHp = 20;
    [SerializeField] private int playerHp = 20;
    
    [Header("Accuracy")] [SerializeField] private int playerNeutralAccuracy = 100;
    [SerializeField] private int playerShootAccuracy = 75;
    [SerializeField] private int playerSlashAccuracy = 95;
    
    private static PlayerData _playerData;
    
    private static TextMeshProUGUI HealthTextPrefab => AssetHelper.GetAssets<TextMeshProUGUI>("TextPrefab").FirstOrDefault();
    private static Canvas ActorCanvas => FindAnyObjectByType<Canvas>();
    
    private static RuntimeAnimatorController PlayerAnimationController => AssetHelper.GetAssets<RuntimeAnimatorController>("Player animations").FirstOrDefault();
    
    private static Sprite PlayerSprite => AssetHelper.GetAssets<Sprite>("Player Idle").FirstOrDefault();
    private static readonly Vector3 PlayerPosition = new Vector3(-8.847f, -2.4f, 0f);

    private static readonly Vector2 PlayerColliderOffset = new Vector2(-1.9f, -1.5f);
    private static readonly Vector2 PlayerColliderSize = new Vector2(6f, 7f);

    private bool _isInvntoryCreated = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        
        Debug.Log("Create New PlayerData");
        _playerData = new PlayerData()
        {
            Stats = new Stats(
                playerMaxHp, 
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

    private void Update()
    {
        if (Keyboard.current[Key.Escape].wasPressedThisFrame && !_isInvntoryCreated)
        {
            if (Inventory.CreateInventory())
                _isInvntoryCreated = true;
        }
        else if (Keyboard.current[Key.Escape].wasPressedThisFrame && _isInvntoryCreated)
        {
            Inventory.DestroyInventory();
            _isInvntoryCreated = false;
        }
    }

    public static PlayerData GetData() { return _playerData; }

    public static void SetPlayerData(PlayerData playerData) { _playerData = playerData; }
    public static void SetPlayerData(Player player) { _playerData = PlayerData.PlayerDataFromPlayer(player); }

    public static Player CreatePlayerFromData(PlayerData playerData)
    {
        Player player;

        player = Actor.CreateActor<Player>(
            "Player",
            playerData.Name,
            PlayerSprite,
            PlayerPosition,
            HealthTextPrefab,
            ActorCanvas,
            new List<DamageType>() { },
            
            playerData.Stats.NeutralAttack,
            playerData.Stats.SlashAttack,
            playerData.Stats.ShootAttack,
            
            playerData.Stats.MaxHp,
            playerData.Stats.Hp,
            
            playerData.Stats.NeutralAccuracy,
            playerData.Stats.SlashAccuracy,
            playerData.Stats.ShootAccuracy
        );
        Animator playerAnimator = player.gameObject.AddComponent<Animator>();
        playerAnimator.runtimeAnimatorController = PlayerAnimationController;

        player.boxCollider2D.size = PlayerColliderSize;
        player.boxCollider2D.offset = PlayerColliderOffset;

        foreach (ItemData itemData in playerData.Inventory)
        {
            player.inventory.Add(Item.CreateItemFromItemData(itemData));
        }
        
        return player;
    }

    public static void GivePlayerItem(string itemName)
    {
        if (!ItemHandler.Items.ContainsKey(itemName))
        {
            Debug.LogError($"No item with the name {itemName} exists");
            return;
        }
        _playerData.Inventory.Add(ItemHandler.Items[itemName]);
    }
}
