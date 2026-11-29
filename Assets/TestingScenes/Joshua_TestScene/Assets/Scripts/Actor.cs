using TMPro;
using UnityEngine;

public class Actor : MonoBehaviour
{
    private TMP_Text HealthText;
    [SerializeField] private int actorDamage;
    [SerializeField] private int actorMaxHealth;
    [SerializeField] private int actorHealth;

    [SerializeField] private string actorName;
    [SerializeField] private Sprite actorSprite;
    [SerializeField] private SpriteRenderer actorRenderer;
    
    public void Initialize(string actorName, Sprite actorSprite, Vector3 actorPosition, int actorDamage = 0, int actorMaxHealth = 0, int actorHealth = 0)
    {
        actorRenderer = gameObject.AddComponent<SpriteRenderer>();
        
        this.actorName = actorName;
        this.actorSprite = actorSprite;
        this.actorDamage = actorDamage;
        this.actorMaxHealth = actorMaxHealth;
        this.actorHealth = actorHealth;
        
        transform.position = actorPosition;
        actorRenderer.sprite = actorSprite;

        HealthText = Instantiate(HealthText, transform);
        HealthText.transform.localPosition = new Vector3(0, 1.5f, 0);

    }
        
    public static T CreateActor<T>(string objectName, string actorName, Sprite actorSprite, Vector3 actorPosition, TMP_Text actorHealthText, int actorDamage, int actorMaxHealth, int actorHealth) where T: Actor
    {
        GameObject actorObject =  new GameObject(objectName);
        T actor = actorObject.AddComponent<T>();
        
        actor.Initialize(actorName, actorSprite, actorPosition, actorDamage, actorMaxHealth, actorHealth);
        return actor;
    }
}
