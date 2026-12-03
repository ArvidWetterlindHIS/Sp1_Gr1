using UnityEngine;

public class Player : Actor
{
        public override void TakeDamage(int damage, Actor source)
        {
                base.TakeDamage(damage, source);
                PlayerData.Health = Health;
                if (PlayerData.Health <= 0)
                {
                        Combat.EndCombat();
                }
        }

        
        public override void Heal(int amount, Actor source)
        {
                base.Heal(amount, source);
                PlayerData.Health = Health;
                Enemy.EnemyAttack(this);
        }

        


}
