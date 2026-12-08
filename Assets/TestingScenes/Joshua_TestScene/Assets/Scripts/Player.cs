using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Actor
{
        public List<Item> inventory = new List<Item>();
        
        public void PlayerDamaged(int damage)
        { 
                TakeDamage(damage);
                PlayerData.Health = Health;
                if (PlayerData.Health <= 0)
                {
                        Combat.EndCombat();
                }
        }

        
        public override void Heal(int amount, Actor source)
        {
                base.Heal(amount, source);
                PlayerData.Health = Health;
                Enemy.EnemyAttack(this);
        }


        public static Actor Target()
        {
                Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                Collider2D hit = Physics2D.OverlapPoint(mousePosition);

                if (hit == null)
                        return null;
                
                Enemy enemy = hit.GetComponent<Enemy>();
                if (enemy != null)
                        return enemy;

                Player player = hit.GetComponent<Player>();
                if (player != null)
                        return player;

                return null;
        }
        
        public IEnumerator Target(Action<Actor> onTargetSelected)
        {
                while (true)
                {
                        if (Mouse.current.leftButton.wasPressedThisFrame)
                        {
                                Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                                Collider2D hit = Physics2D.OverlapPoint(mousePosition);

                                if (hit != null)
                                {
                                        Actor target = hit.GetComponent<Actor>();

                                        if (target != null)
                                        {
                                                onTargetSelected?.Invoke(target);
                                                yield break;
                                        }
                                }
                        }

                        yield return null;
                }
        }


}
