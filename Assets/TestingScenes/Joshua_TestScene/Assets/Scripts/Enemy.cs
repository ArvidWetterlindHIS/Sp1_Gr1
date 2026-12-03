using UnityEngine;



public class Enemy : Actor
{
    public override void TakeDamage(int damage, Actor actor)
    {
        base.TakeDamage(damage, actor);
        EnemyAttack(actor);
    }

    public static void EnemyAttack(Actor player)
    {
        for (int i = 0; i <= CombatHandler.enemyAmount; i++)
        {
            player.TakeDamage(1, player);
            // PLAY ENEMY ATTACK ANIMATION HERE TOO
        }
    }



}
