using System.Collections;
using UnityEngine;



public class Enemy : Actor
{
    private IEnumerator EndCombatAfterDeathAnimation()
    {
        yield return new WaitForSeconds(1f);
        Combat.EndCombat();
    }
    public void EnemyDamaged(int damage, Actor actor)
    {
        TakeDamage(damage);
        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        foreach (Player player in players)
        {
            if (player.Health == 0)
            {
                SceneChanger.QuitGame();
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
                enemyAnimator.SetTrigger("Hit");
            } 
        }
		
        //EnemyAttack(actor);
		if (AllEnemiesDead())
        {
            Combat.EndCombat();
            return;
        }
        
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            Animator enemyAnimator = enemy.GetComponent<Animator>();
            if (enemy.Health <= 0)
            {
                enemyAnimator.SetBool("Dead", true);

            }
        }
        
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
    
    private static bool AllEnemiesDead()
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
