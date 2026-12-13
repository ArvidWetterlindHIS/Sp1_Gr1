using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class Player : Actor
{
    public List<Item> inventory = new List<Item>();

    public void PlayerDamaged(int damage)
    {
        TakeDamage(damage);

        if (Stats.Hp <= 0)
        {
            Combat.EndCombat();
        }
    }

    public IEnumerator Target(string userName, Stats userStats, Action<Actor> onTargetSelected)
    {
        while (true)
        {
            GameObject targetObject;

            if (GameObject.Find("TargetIndicatorPrefab(Clone)") == null)
            {
                List<GameObject> objects = AssetHelper.GetAssets<GameObject>("TargetIndicatorPrefab");
                GameObject tempObject = objects.FirstOrDefault();

                targetObject = Instantiate(tempObject, GameObject.Find("Canvas").transform);
                TextMeshProUGUI targetText = targetObject.GetComponentInChildren<TextMeshProUGUI>();

                targetText.text = $"{userName} needs a target.\nClick an enemy to select your target.";
            }


            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Collider2D hit = Physics2D.OverlapPoint(mousePosition);

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (hit != null)
                {
                    Actor target = hit.GetComponent<Actor>();

                    if (target != null && target is Enemy)
                    {
                        if (!AccuracyCheck(userStats))
                        {
                            Debug.Log($"{userName} missed!");
                            
                            Destroy(GameObject.Find("TargetIndicatorPrefab(Clone)"));
                            
                            // Play miss sound? Maybe move Accuracy check in to EnemyAttacked?
                            
                            yield break;
                        }

                        onTargetSelected?.Invoke(target);

                        // Waits until the next frame to move forward. This is to stop the next coroutine from
                        // reading the same input that this coroutine got and thous skipping the input check.
                        yield return new WaitForNextFrameUnit();

                        Destroy(GameObject.Find("TargetIndicatorPrefab(Clone)"));

                        yield break;
                    }
                }
            }

            yield return null;
        }
    }

    public static bool AccuracyCheck(Stats stats)
    {
        if (stats.Accuracy == 100)
            return true;

        return stats.Accuracy >= Random.Range(1, 101);
    }
}