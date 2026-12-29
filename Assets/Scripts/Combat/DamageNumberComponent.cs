using UnityEngine;

public class DamageNumberComponent : MonoBehaviour
{
    private float _timeAlive;
    private float _lifeTime = 1;
    
    private Rigidbody2D _rigidbody2D => GetComponent<Rigidbody2D>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody2D.gravityScale *= 0.50f;
        _rigidbody2D.AddForce(new Vector2(Random.Range(-50, 51), 250));
    }
    
    void Update()
    {
        _timeAlive += Time.deltaTime;
        
        if (_timeAlive > _lifeTime)
        {
            Destroy(gameObject);
        }
    }
}
