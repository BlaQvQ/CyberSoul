using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 10f;
    public float damage = 1f;
    public float lifeTime = 5f;

    private void Start()
    {
        Rigidbody2D rgBody = GetComponent<Rigidbody2D>();
        if (rgBody != null)
        {
            rgBody.linearVelocity = transform.right * speed;
        }

        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.gameObject.TryGetComponent(out PlayerHealth playerHealth))
        {
            playerHealth.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}