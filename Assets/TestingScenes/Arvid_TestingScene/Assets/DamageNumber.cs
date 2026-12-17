using TMPro;
using UnityEngine;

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
        
        body.AddForce(new Vector2(Random.Range(-20, 30), 100));
    }

    private static GameObject InitializeDamageNumber(string text, DamageNumberType damageNumberType)
    {
        GameObject damageNumberObject = new GameObject($"DamageNumber: {text}");
        damageNumberObject.transform.SetParent(GameObject.Find("Canvas").transform);
        damageNumberObject.transform.position = Vector3.zero;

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
}
