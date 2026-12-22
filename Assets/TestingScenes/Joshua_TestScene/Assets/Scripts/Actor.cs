using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class Actor : MonoBehaviour
{
    private TextMeshProUGUI actorHealthText;
    private Canvas actorCanvas;
    
    //[SerializeField] private int actorDamage;
    //[SerializeField] private int actorMaxHealth;
    //[SerializeField] private int actorHealth;

    private List<DamageType> _weaknesses = new List<DamageType>();
    public List<DamageType> Weaknesses => _weaknesses;

    [SerializeField] private string actorName;
    [SerializeField] private Sprite actorSprite;
    [SerializeField] public SpriteRenderer actorRenderer;

    [SerializeField] public BoxCollider2D boxCollider2D;
    [SerializeField] public AudioSource audioSource;
    

    public Dictionary<string, Sprite> sprites => GetSprites();

    public Sprite Sprite => actorRenderer.sprite;

    private Dictionary<string, Sprite> GetSprites()
    {
        List<Sprite> t = AssetHelper.GetAssets<Sprite>("Skeleton");

        Dictionary<string, Sprite> s = new Dictionary<string, Sprite>();
        foreach (Sprite sprite in t)
        {
            s.Add(sprite.name, sprite);
        }

        return s;
    }

    public Stats Stats;

    public string Name => actorName;
    public int Health => Stats.Hp;
    public int Attack => Stats.NeutralAttack;

    public void Initialize(string actorName, Sprite actorSprite, Vector3 actorPosition, TextMeshProUGUI actorHealthText, Canvas actorCanvas, List<DamageType> weaknesses = null, int actorNeutralAttack = 0, int actorSlashAttack = 0, int actorShootAttack = 0, int actorMaxHealth = 0, int actorHealth = 0, int actorNeutralAccuracy = 0, int actorSlashAccuracy = 0, int actorShootAccuracy = 0)
    {
        actorRenderer = gameObject.AddComponent<SpriteRenderer>();
        boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
        audioSource = gameObject.AddComponent<AudioSource>();
        
        _weaknesses = weaknesses;
        
        this.actorName = actorName;
        this.actorSprite = actorSprite;

        Stats = new Stats(actorMaxHealth, actorHealth, actorNeutralAttack, actorSlashAttack, actorShootAttack, actorNeutralAccuracy, actorSlashAccuracy, actorShootAccuracy); 
        //this.actorDamage = actorDamage;
        //this.actorMaxHealth = actorMaxHealth;
        //this.actorHealth = actorHealth;
        this.actorCanvas = actorCanvas;
        
        transform.position = actorPosition;
        actorRenderer.sprite = actorSprite;

        this.actorHealthText = Instantiate(actorHealthText, actorCanvas.transform);
        this.actorHealthText.transform.localPosition = new Vector3(0, 1.5f, 0);
        
        this.actorHealthText.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        this.actorHealthText.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        
        //this.actorDamageButton = Instantiate(actorDamageButton, actorCanvas.transform);
        //this.actorDamageButton.transform.localPosition = new Vector3(0, -3f, 0);
        boxCollider2D.size = actorRenderer.size;
        
        /*
        if (this is Enemy)
        {
            this.actorDamageButton.GetComponentInChildren<TextMeshProUGUI>().text = "Attack";
            Player player = FindFirstObjectByType<Player>();
            this.actorDamageButton.onClick.AddListener(() =>
            {
                if (player != null)
                {
                    Enemy enemy = (Enemy)this;
                    enemy.EnemyDamaged(player.Attack, player);
                }
            });
        }

        if (this is Player)
        {
            this.actorDamageButton.GetComponentInChildren<TextMeshProUGUI>().text = "Heal";
            this.actorDamageButton.onClick.AddListener(() =>
            {
                Heal(5, this);
            });
                
        */
        
        UpdateHealthText();
    }
        
    public static T CreateActor<T>(string objectName, string actorName, Sprite actorSprite, Vector3 actorPosition, TextMeshProUGUI actorHealthText, Canvas actorCanvas, List<DamageType> weaknesses, int actorNeutralAttack, int actorSlashAttack, int actorShootAttack, int actorMaxHealth, int actorHealth, int actorNeutralAccuracy, int actorSlashAccuracy, int actorShootAccuracy) where T: Actor
    {
        GameObject actorObjectParant = new GameObject("Actor");
        actorObjectParant.transform.position = actorPosition;
        
        GameObject actorObject =  new GameObject(objectName);
        actorObject.transform.SetParent(actorObjectParant.transform);
        
        T actor = actorObject.AddComponent<T>();
        
        actor.Initialize(actorName, actorSprite, actorPosition, actorHealthText, actorCanvas, weaknesses, actorNeutralAttack, actorSlashAttack, actorShootAttack, actorMaxHealth, actorHealth, actorNeutralAccuracy, actorSlashAccuracy, actorShootAccuracy);
        return actor;
    }

    public void UpdateHealthText()
    {
        actorHealthText.text = actorName + "\nHP:" + Stats.Hp + "/" +  Stats.MaxHp;
    }
    
    public void TakeDamage(int damage)
    {
        Stats.SetHp(Mathf.Max(0, Stats.Hp - damage));
        UpdateHealthText();
    }

    public void Heal(int amount)
    {
        Stats.SetHp(Mathf.Min(Stats.MaxHp, Stats.Hp + amount));
        UpdateHealthText();
    }
    
    public void LateUpdate() //text follows each actor
    {
        if (actorHealthText == null || actorCanvas == null || Camera.main == null)
        {
            return;
        }
        
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(transform.position + new Vector3(0, 3f, 0));
        
        Camera canvasCamera = actorCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : actorCanvas.worldCamera;
        
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(actorCanvas.transform as RectTransform, screenPosition, canvasCamera, out Vector2 localPosition))
        {
            actorHealthText.rectTransform.anchoredPosition = localPosition;
        }
    }
    
    public bool _animationFinished = true;

    public void AnimationFinished()
    {
        _animationFinished = true;
    }
    
    public IEnumerator PlayDeathAnimation()
    {
        _animationFinished = false;

        Animator animator = GetComponent<Animator>();
        animator.SetBool("Dead", true);

        yield return new WaitUntil(() => _animationFinished);
        
        if (Enemy.AllEnemiesDead())
        {
            Combat.EndCombat();
        }
    }

    public IEnumerator WaitForAnimation()
    {
        _animationFinished = false;

        yield return new WaitUntil(() => _animationFinished);
    }
}
