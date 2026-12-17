using System;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class DamageNumber : MonoBehaviour
{
    private float _timeAlive;
    private float _lifeTime = Random.Range(2, 3);
    
    private string _text;
    private DamageNumberType _damageNumberType;

    
    
    public static void CreateDamageNumber(string text, DamageNumberType damageNumberType)
    {
        GameObject damageNumberObject = InitializeDamageNumber(text, damageNumberType);
        Rigidbody2D body = damageNumberObject.AddComponent<Rigidbody2D>();
        
        DamageNumberComponent t = damageNumberObject.AddComponent<DamageNumberComponent>();
        
        damageNumberObject.transform.localPosition = Vector3.zero;
    }

    private static GameObject InitializeDamageNumber(string text, DamageNumberType damageNumberType)
    {
        GameObject damageNumberObject = new GameObject($"DamageNumber: {text}");
        damageNumberObject.transform.SetParent(GameObject.Find("Canvas").transform);

        TextMeshProUGUI damageNumberUi = damageNumberObject.AddComponent<TextMeshProUGUI>();
        damageNumberUi.text = text;
        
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

    private void Update()
    {
        _timeAlive += Time.deltaTime;
        
        if (_timeAlive > _lifeTime)
        {
            Destroy(gameObject);
        }
    }
}
