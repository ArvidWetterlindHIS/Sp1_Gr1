using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.InputSystem;

public class StaticEventButton : MonoBehaviour
{
    public static event Action OnButtonClicked;

    [SerializeField] private SpriteRenderer buttonSprite;
    [SerializeField] private BoxCollider2D buttonCollider2D;

    void Start()
    {
        
    }

    private void Update()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mousePosition);

        if (hit != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
           OnButtonClicked!.Invoke(); 
        }
    }
}