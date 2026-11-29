using UnityEngine;

public class Player : Actor
{
        public override void TakeDamage(int damage)
        {
                base.TakeDamage(damage);
                PlayerData.Health -= Health;
        }

        public override void Heal(int amount)
        {
                base.Heal(amount);
                PlayerData.Health = Health;
        }


        // [SerializeField] private string playerName = "Scab";
        // [SerializeField] private Sprite playerSprite;
        // [SerializeField] private SpriteRenderer playerRenderer;
        //

        // public void Initialize(string playerName, Sprite playerSprite, Vector3 playerPosition)
        // {
        //     playerRenderer = gameObject.AddComponent<SpriteRenderer>();
        //     this.playerName = playerName;
        //     this.playerSprite = playerSprite;
        //     transform.position = playerPosition;
        //     playerRenderer.sprite = playerSprite;
        // }
        //
        // public static Player CreatePlayer(string objectName, string playerName, Sprite playerSprite, Vector3 playerPosition)
        // {
        //         GameObject playerObject =  new GameObject(objectName);
        //         Player player = playerObject.AddComponent<Player>();
        //         player.Initialize(playerName, playerSprite, playerPosition);
        //         return player;
        // }


}
