using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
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
        
        public IEnumerator Target(Action<Actor> onTargetSelected)
        {
                while (true)
                {
                        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                        Collider2D hit = Physics2D.OverlapPoint(mousePosition);
                        
                        if (Mouse.current.leftButton.wasPressedThisFrame)
                        {
                                if (hit != null)
                                {
                                        Actor target = hit.GetComponent<Actor>();
                                        
                                        if (target != null && target is Enemy)
                                        {
                                                onTargetSelected?.Invoke(target);
                                                
                                                // Waits until the next frame to move forward. This is to stop the next coroutine from
                                                // reading the same input that this coroutine got and thous skipping the input check.
                                                yield return new WaitForNextFrameUnit();
                                                
                                                yield break;
                                        }
                                }
                        }
                        
                        yield return null;
                }
        }
}
