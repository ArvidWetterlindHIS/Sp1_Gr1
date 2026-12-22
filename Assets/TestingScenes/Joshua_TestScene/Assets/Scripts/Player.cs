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
            Combat.EndCombat();
            Combat.KillPlayer();
        }
    }

    public void TypeAttack(int damage, Actor target, DamageType damageType)
    {
        DamageNumberType damageNumberType = DamageNumberType.Normal;
        
        if (target.Weaknesses.Contains(damageType))
        {
            damageNumberType = DamageNumberType.Weakness;
            damage *= 2;   
        }
        
        AttackEnemy(damage, target, damageType, damageNumberType);
    }
    
    public void AttackEnemy(int damage, Actor target, DamageType damageType = DamageType.None, DamageNumberType damageNumberType = DamageNumberType.Normal)
    {
        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        
        foreach (Player player in players)
        {
            CombatHandler[] combatler = FindObjectsByType<CombatHandler>(FindObjectsSortMode.None); 
            CombatHandler combatHandler = combatler[0];
            CombatHandler combatHandy = combatHandler.GetComponent<CombatHandler>();
            
            Animator playerAnimator = player.GetComponent<Animator>();
            AudioSource playerAudioSource = player.GetComponent<AudioSource>();
            
            if (playerAnimator != null)
            {
                if (DamageType.Shoot == damageType)
                {
                    playerAnimator.SetTrigger("Attack");
                    playerAudioSource.PlayOneShot(combatHandy.PlayerShoot);
                    playerAudioSource.PlayOneShot(combatHandy.enemyHit);
                }

                if (DamageType.Slash == damageType)
                {
                    playerAnimator.SetTrigger("Slash");
                    playerAudioSource.PlayOneShot(combatHandy.PlayerSlash);
                    playerAudioSource.PlayOneShot(combatHandy.enemyHit);
                    
                }
            }
        }
        
        // Check if the attacker missed.
        if (!CombatHelper.AccuracyCheck(Stats, damageType))
        {
            Debug.Log($"{Name} missed!");
            
            DamageNumber.CreateDamageNumber(damage.ToString(), DamageNumberType.Miss, target.transform.position);
            
            
            Destroy(GameObject.Find("TargetIndicatorPrefab(Clone)"));
            
            CombatHandler[] combatler = FindObjectsByType<CombatHandler>(FindObjectsSortMode.None); 
            CombatHandler combatHandler = combatler[0];
            CombatHandler combatHandy = combatHandler.GetComponent<CombatHandler>();
            
            Player[] playery = FindObjectsByType<Player>(FindObjectsSortMode.None); 
            Player player = playery[0];
            AudioSource playerAudioSource = player.GetComponent<AudioSource>();
            
            StartCoroutine(WaitForAnimation());
            playerAudioSource.PlayOneShot(combatHandy.attackMiss);
            
            // Play miss sound? Maybe move Accuracy check in to EnemyAttacked?
                            
            return;
        }
        
        DamageNumber.CreateDamageNumber(damage.ToString(), damageNumberType, target.transform.position);
        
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