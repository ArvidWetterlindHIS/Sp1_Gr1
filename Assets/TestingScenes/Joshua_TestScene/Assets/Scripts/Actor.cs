using System;
using TMPro;
using UnityEngine;

public class Actor : MonoBehaviour
{
    private TMP_Text actorHealthText;
    
    [SerializeField] private int actorDamage;
    [SerializeField] private int actorMaxHealth;
    [SerializeField] private int actorHealth;

    [SerializeField] private string actorName;
    [SerializeField] private Sprite actorSprite;
    [SerializeField] private SpriteRenderer actorRenderer;
    
    public int Health => actorHealth;
    
    public void Initialize(string actorName, Sprite actorSprite, Vector3 actorPosition, TMP_Text actorHealthText, int actorDamage = 0, int actorMaxHealth = 0, int actorHealth = 0)
    {
        actorRenderer = gameObject.AddComponent<SpriteRenderer>();
        
        this.actorName = actorName;
        this.actorSprite = actorSprite;
        this.actorDamage = actorDamage;
        this.actorMaxHealth = actorMaxHealth;
        this.actorHealth = actorHealth;
        
        transform.position = actorPosition;
        actorRenderer.sprite = actorSprite;

        actorHealthText = Instantiate(actorHealthText, transform);
        actorHealthText.transform.localPosition = new Vector3(0, 1.5f, 0);
        
        UpdateHealthText();
    }
        
    public static T CreateActor<T>(string objectName, string actorName, Sprite actorSprite, Vector3 actorPosition, TMP_Text actorHealthText, int actorDamage, int actorMaxHealth, int actorHealth) where T: Actor
    {
        GameObject actorObject =  new GameObject(objectName);
        T actor = actorObject.AddComponent<T>();
        
        actor.Initialize(actorName, actorSprite, actorPosition, actorHealthText, actorDamage, actorMaxHealth, actorHealth);
        return actor;
    }

    public void UpdateHealthText()
    {
        actorHealthText.text = actorName + "\nHP:" + actorHealth + "/" +  actorMaxHealth;
    }
    
    public virtual void TakeDamage(int damage)
    {
        actorHealth = Mathf.Max(0, actorHealth - damage);
        UpdateHealthText();
    }

    public virtual void Heal(int amount)
    {
        actorHealth = Mathf.Min(actorMaxHealth, actorHealth + amount);
        UpdateHealthText();
    }
}
