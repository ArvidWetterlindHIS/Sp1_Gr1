using System;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class DamageNumber : MonoBehaviour
{
    private string _text;
    private DamageNumberType _damageNumberType;
    
    public static void CreateDamageNumber(string text, DamageNumberType damageNumberType, Vector3 position)
    {
        GameObject damageNumberObject = InitializeDamageNumber(text, damageNumberType);
        Rigidbody2D body = damageNumberObject.AddComponent<Rigidbody2D>();
        
        DamageNumberComponent damageNumberComponent = damageNumberObject.AddComponent<DamageNumberComponent>();
        
        damageNumberObject.transform.position = position + Vector3.back;
    }

    private static GameObject InitializeDamageNumber(string text, DamageNumberType damageNumberType)
    {
        GameObject damageNumberObject = new GameObject("DamageNumber");
  
        TextMeshPro damageNumberUi = damageNumberObject.AddComponent<TextMeshPro>();
        damageNumberUi.text = text;
        damageNumberUi.alignment = TextAlignmentOptions.Center;
        damageNumberUi.fontSize = 6.5f;
        
        switch (damageNumberType)
        {
            case DamageNumberType.Normal:
                damageNumberUi.color = Color.lightGray;
                break;
            case DamageNumberType.Weakness:
                damageNumberUi.color = Color.softYellow;
                break;
            case DamageNumberType.Miss:
                damageNumberUi.text = "Miss!";
                damageNumberUi.color = Color.dimGray;
                break;
        }
        
        return damageNumberObject;
    }
}
