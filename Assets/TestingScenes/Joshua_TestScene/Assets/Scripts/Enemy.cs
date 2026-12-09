using System.Collections;
using UnityEngine;



public class Enemy : Actor
{

    public static IEnumerator EnemyAttack(Actor player)
    {
        yield return player.StartCoroutine(EnemyAttackSequence(player));

    }
    
    public static bool AllEnemiesDead()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        { 
            if (enemy.Health > 0)
            {
                return false;
            }
        }
        return true;
    }
    
    
}
