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
            CombatHandler[] combatler = FindObjectsByType<CombatHandler>(FindObjectsSortMode.None); 
            CombatHandler combatHandler = combatler[0];
            CombatHandler combatHandy = combatHandler.GetComponent<CombatHandler>();
                
            Enemy[] enemiesArray = FindObjectsByType<Enemy>(FindObjectsSortMode.None); 
            Enemy firstEnemy = enemiesArray[0];
            AudioSource enemyAudioSource = firstEnemy.GetComponent<AudioSource>();

            if (enemyAnimator == null) continue;

            enemy._animationFinished = false;
            enemyAnimator.SetTrigger("Attack");
            enemyAudioSource.PlayOneShot(combatHandy.enemyAttack);
            enemyAudioSource.PlayOneShot(combatHandy.PlayerHit);

            yield return new WaitUntil(() => enemy == null || enemy._animationFinished);

            // Check if the attacker missed.
            if (!CombatHelper.AccuracyCheck(enemy.Stats, DamageType.None))
            {
                Debug.Log($"{enemy.name} missed!");
                
                enemyAudioSource.PlayOneShot(combatHandy.attackMiss);
                
                DamageNumber.CreateDamageNumber(enemy.Stats.NeutralAttack.ToString(), DamageNumberType.Miss, player.transform.position);
                continue;
            }

            DamageNumber.CreateDamageNumber(enemy.Stats.NeutralAttack.ToString(), DamageNumberType.Normal, player.transform.position);
            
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
