using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 10f;
    public float damage = 1f;
    public float lifeTime = 3f;

    void Start()
    {
        Rigidbody2D body = GetComponent<Rigidbody2D>();

        if (body != null)
        {
            // Nadajemy stałą prędkość do przodu względem obrotu pocisku
            body.linearVelocity = transform.right * speed;
        }

        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            PlayerHealth plrHp = col.gameObject.GetComponent<PlayerHealth>();

            if (plrHp != null)
            {
                plrHp.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }
}