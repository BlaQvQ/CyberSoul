using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 1;
    public float lifetime = 5;
    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;
            BossHealth bossHealth = collision.gameObject.GetComponent<BossHealth>();
            if(bossHealth != null)
            {
                bossHealth.TakeDamage(damage);
            }

            EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
            if(enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage, knockbackDirection, 10f);
            }
        }
        Destroy(gameObject);
    }
}