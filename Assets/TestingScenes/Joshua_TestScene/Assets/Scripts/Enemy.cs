using System.Collections;
using UnityEngine;



public class Enemy : Actor
{
    
    public IEnumerator PlayDeathAnimation()
    {
        AnimationHandler._animationFinished = false;

        Animator animator = GetComponent<Animator>();
        animator.SetBool("Dead", true);

        yield return new WaitUntil(() => AnimationHandler._animationFinished);
        if (Enemy.AllEnemiesDead())
        {
            Combat.EndCombat();
        }
    }

    public IEnumerator WaitForAnimation()
    {
        AnimationHandler._animationFinished = false;

        yield return new WaitUntil(() => AnimationHandler._animationFinished);
    }
    public void EnemyDamaged(int damage, Actor actor)
    {
        TakeDamage(damage);
        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        foreach (Player player in players)
        {
            if (player.Health == 0)
            {
                StartCoroutine(PlayDeathAnimation());
                return;
            }
            Animator playerAnimator = player.GetComponent<Animator>();
            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger("Attack");
            }

            
            Animator enemyAnimator = actor.GetComponent<Animator>();
            if (enemyAnimator != null)
            {
                StartCoroutine(WaitForAnimation());
                enemyAnimator.SetTrigger("Hit");
            } 
        }
        
        
		
        
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            Animator enemyAnimator = enemy.GetComponent<Animator>();
            if (enemy.Health <= 0)
            {
                PlayDeathAnimation();

            }
        }
        
        
        
    }

    private static IEnumerator EnemyAttackSequence(Actor player)
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            if (enemy.Health <= 0 || enemy == null) continue;     
            
            
            Animator enemyAnimator = enemy.GetComponent<Animator>();
            if (enemyAnimator != null)
            {
                enemyAnimator.SetTrigger("Attack");
            }
            
            Animator playerAnimator = player.GetComponent<Animator>();
            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger("Hit");
            }
        }
    }

    public static void EnemyAttack(Actor player)
    {
        EnemyAttackSequence(player);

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
