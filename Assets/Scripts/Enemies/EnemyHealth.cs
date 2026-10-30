using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealthEnemy = 3f;
    public float damageToPlayer = 1f;
    public bool diesOnCollisionWithPlayer = false;
    public Image healthBarFill;
    private float currentHealthEnemy;

    private void Start()
    {
        currentHealthEnemy = maxHealthEnemy;
    }

    public void TakeDamage(float damageAmount, Vector2 hitDirection = default, float knockbackForce = 0f)
    {
        currentHealthEnemy -= damageAmount;
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHealthEnemy / maxHealthEnemy;
        }

        if (knockbackForce > 0f  && TryGetComponent(out Rigidbody2D rgBody) && rgBody.bodyType == RigidbodyType2D.Dynamic)
        {
            rgBody.linearVelocity = Vector2.zero;
            rgBody.AddForce(hitDirection * knockbackForce, ForceMode2D.Impulse);
        }

        if (currentHealthEnemy <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(collision.gameObject.TryGetComponent(out PlayerHealth playerHealth))
            {
                playerHealth.TakeDamage(damageToPlayer);
            }
            if(diesOnCollisionWithPlayer)
            {
                Die();
            }
        }
    }
}