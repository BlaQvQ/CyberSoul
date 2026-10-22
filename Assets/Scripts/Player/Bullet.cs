using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 1f;
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth enHp = col.gameObject.GetComponent<EnemyHealth>();
            if (enHp != null)
            {
                Vector2 kbDir = (col.transform.position - transform.position).normalized;
                enHp.TakeDamage(damage, kbDir, 10f);
            }

            BossHealth bossHp = col.gameObject.GetComponent<BossHealth>();
            if (bossHp != null)
            {
                Vector2 kbDir = (col.transform.position - transform.position).normalized;
                bossHp.TakeDamage(damage, kbDir, 0f);
            }
        }

        Destroy(gameObject);
    }
}