using System.Collections;
using UnityEngine;

public class Enemy : Actor
{

    public static IEnumerator AttackPlayer(Actor player)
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

    private static IEnumerator EnemyAttackSequence(Actor player)
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            if (enemy.Health <= 0 || enemy == null) continue;     
            
            Animator enemyAnimator = enemy.GetComponent<Animator>();

            if (enemyAnimator == null) continue;

            enemy._animationFinished = false;
            enemyAnimator.SetTrigger("Attack");

            yield return new WaitUntil(() => enemy == null || enemy._animationFinished);

            // Check if the attacker missed.
            if (!CombatHelper.AccuracyCheck(enemy.Stats, DamageType.None))
            {
                Debug.Log($"{enemy.name} missed!");
                
                // Play Miss sound
                
                continue;
            }
            
            if (enemy == null || player == null || player.Health <= 0)
            {
                yield break;
            }

            Animator playerAnimator = player.GetComponent<Animator>();
            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger("Hit");
            }
            ((Player)player).PlayerDamaged(enemy.Stats.NeutralAttack);
        }   
    }
}
