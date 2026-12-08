using System.Collections;
using UnityEngine;



public class Enemy : Actor
{
    private bool animationFinished = true;

    public void AnimationFinished()
    {
        animationFinished = true;
    }

    private IEnumerator PlayDeathAnimation()
    {
        animationFinished = false;

        Animator animator = GetComponent<Animator>();
        animator.SetBool("Dead", true);

        yield return new WaitUntil(() => animationFinished);
        if (AllEnemiesDead())
        {
            Combat.EndCombat();
        }
    }

    private IEnumerator WaitForAnimation()
    {
        animationFinished = false;

        yield return new WaitUntil(() => animationFinished);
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
		
<<<<<<< Updated upstream
        //EnemyAttack(actor);
		if (AllEnemiesDead())
        {
            Combat.EndCombat();
            return;
        }
        
=======
>>>>>>> Stashed changes
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            Animator enemyAnimator = enemy.GetComponent<Animator>();
            if (enemy.Health <= 0)
            {
                PlayDeathAnimation();

            }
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
