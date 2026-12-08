using UnityEngine;

public class Player : Actor
{
        public void PlayerDamaged(int damage)
        {
                TakeDamage(damage);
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
