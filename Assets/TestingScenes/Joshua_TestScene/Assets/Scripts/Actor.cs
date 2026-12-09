using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class Actor : MonoBehaviour
{
    private TextMeshProUGUI actorHealthText;
    private Canvas actorCanvas;
    
    //[SerializeField] private int actorDamage;
    //[SerializeField] private int actorMaxHealth;
    //[SerializeField] private int actorHealth;

    [SerializeField] private string actorName;
    [SerializeField] private Sprite actorSprite;
    [SerializeField] public SpriteRenderer actorRenderer;

    [SerializeField] public BoxCollider2D boxCollider2D;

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
    public int Attack => Stats.Attack;
    
    public void Initialize(string actorName, Sprite actorSprite, Vector3 actorPosition, TextMeshProUGUI actorHealthText, Canvas actorCanvas, int actorDamage = 0, int actorMaxHealth = 0, int actorHealth = 0, int actorAccuracy = 100)
    {
        actorRenderer = gameObject.AddComponent<SpriteRenderer>();
        boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
        
        this.actorName = actorName;
        this.actorSprite = actorSprite;

        Stats = new Stats(actorMaxHealth, actorHealth, actorDamage, actorAccuracy); 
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
        
    public static T CreateActor<T>(string objectName, string actorName, Sprite actorSprite, Vector3 actorPosition, TextMeshProUGUI actorHealthText, Canvas actorCanvas, int actorDamage, int actorMaxHealth, int actorHealth) where T: Actor
    {
        GameObject actorObject =  new GameObject(objectName);
        T actor = actorObject.AddComponent<T>();
        
        actor.Initialize(actorName, actorSprite, actorPosition, actorHealthText, actorCanvas, actorDamage, actorMaxHealth, actorHealth);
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
        
        // Vector3 buttonScreenPosition = Camera.main.WorldToScreenPoint(transform.position + new Vector3(0, -3f, 0));
        //
        // if (RectTransformUtility.ScreenPointToLocalPointInRectangle(actorCanvas.transform as RectTransform, buttonScreenPosition, canvasCamera, out Vector2 buttonLocalPosition))
        // {
        //     actorDamageButton.GetComponent<RectTransform>().anchoredPosition = buttonLocalPosition;
        // }
        
        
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
    public void EnemyDamaged(int damage)
    {
        TakeDamage(damage);
        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        foreach (Player player in players)
        {
            if (Health <= 0)
            {
                StartCoroutine(PlayDeathAnimation());
                return;
            }
            Animator playerAnimator = player.GetComponent<Animator>();
            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger("Attack");
            }

            
            Animator enemyAnimator = GetComponent<Animator>();
            if (enemyAnimator != null)
            {
                StartCoroutine(WaitForAnimation());
                enemyAnimator.SetTrigger("Hit");
            } 
        }
        
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            Animator enemyAnimator = enemy.GetComponent<Animator>();
            if (enemy.Health <= 0)
            {
                StartCoroutine(PlayDeathAnimation());

            }
        }
        
    }

    protected static IEnumerator EnemyAttackSequence(Actor player)
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            if (enemy.Health <= 0 || enemy == null) continue;     
            
            Animator enemyAnimator = enemy.GetComponent<Animator>();


            if (enemyAnimator == null) continue;

            enemy._animationFinished = false;
            enemyAnimator.SetTrigger("Attack");

            yield return new WaitUntil(() => enemy == null || enemy._animationFinished);

            if (enemy == null || player == null || player.Health <= 0)
            {
                yield break;
            }

            Animator playerAnimator = player.GetComponent<Animator>();
            if (playerAnimator != null)
            {
                playerAnimator.SetTrigger("Hit");
            }
            ((Player)player).PlayerDamaged(enemy.Stats.Attack);
        }   
    }
}
