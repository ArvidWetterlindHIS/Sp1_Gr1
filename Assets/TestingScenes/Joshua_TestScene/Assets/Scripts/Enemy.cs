using UnityEngine;



public class Enemy : Actor
{
    public override void TakeDamage(int damage, Actor actor)
    {
        base.TakeDamage(damage, actor);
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
            
            player.TakeDamage(1, player);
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
