using System.Collections.Generic;
using UnityEngine;

public class Player : Actor
{
    public List<Item> inventory = new List<Item>();

    public void PlayerDamaged(int damage)
    {
        TakeDamage(damage);

        if (Stats.Hp <= 0)
        {
            Combat.KillPlayer();
        }
    }

    public void TypeAttack(int damage, Actor target, DamageType damageType)
    {
        Debug.Log(damageType);
        Debug.Log(damage);
        
        if (target.Weaknesses.Contains(damageType))
            damage *= 2;
        
        Debug.Log(damage);
        
        AttackEnemy(damage, target, damageType);
    }
    
    public void AttackEnemy(int damage, Actor target, DamageType damageType = DamageType.None)
    {
        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        foreach (Player player in players)
        {
            Animator playerAnimator = player.GetComponent<Animator>();

            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger("Attack");
            }
        }

        // Check if the attacker missed.
        if (!CombatHelper.AccuracyCheck(Stats, damageType))
        {
            Debug.Log($"{Name} missed!");
                            
            Destroy(GameObject.Find("TargetIndicatorPrefab(Clone)"));
                            
            // Play miss sound? Maybe move Accuracy check in to EnemyAttacked?
                            
            return;
        }
        
        target.TakeDamage(damage);
        
        if (target.Health <= 0)
        {
            target.boxCollider2D.enabled = false;
            StartCoroutine(target.PlayDeathAnimation());
            return;
        }
        
        Animator enemyAnimator = target.GetComponent<Animator>();
        if (enemyAnimator != null)
        {
            StartCoroutine(WaitForAnimation());
            enemyAnimator.SetTrigger("Hit");
        }
    }
}