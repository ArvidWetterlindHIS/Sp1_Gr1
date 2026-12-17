using UnityEngine;

public class DamageNumberComponent : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D => GetComponent<Rigidbody2D>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody2D.gravityScale *= 20;
        _rigidbody2D.AddForce(new Vector2(Random.Range(-2000, 2001), 10000));
    }
}
