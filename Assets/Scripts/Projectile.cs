using UnityEngine;

public class Projectile : MonoBehaviour
{
    Rigidbody2D rigidbody2d;

    void Awake()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // гвинтик, що полетів за межі рівня, більше не потрібен
        if (transform.position.magnitude > 100.0f)
        {
            Destroy(gameObject);
        }
    }

    public void Launch(Vector2 direction, float force)
    {
        rigidbody2d.AddForce(direction * force);
    }

    // колайдер ворога — тригер, тому влучання ловимо тут
    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.Fix();
            Destroy(gameObject);
        }
    }

    // вода, ящики, будинки — гвинтик просто зникає
    void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}
