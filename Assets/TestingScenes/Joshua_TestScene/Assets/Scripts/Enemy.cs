using UnityEngine;



public class Enemy : Actor
{
    public void EnemyDamaged(int damage, Actor actor)
    {
        TakeDamage(damage);
        if (AllEnemiesDead())
        {
            Combat.EndCombat();
            return;
        }
        EnemyAttack(actor);
    }

    public static void EnemyAttack(Actor player)
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            if (enemy.Health <= 0) continue;

            Player playerPlayer = (Player)player;
            playerPlayer.PlayerDamaged(1);
            
            // PLAY ENEMY ATTACK ANIMATION HERE TOO
        }
    }
    private static bool AllEnemiesDead()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies)
        {
            if (enemy.Health > 0)
                return false;
        }

        return true;
    }



}
