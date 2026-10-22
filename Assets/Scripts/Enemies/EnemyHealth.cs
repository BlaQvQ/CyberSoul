using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 3f;
    public float damageToPlayer = 1f;
    public bool diesOnContact = false;

    private float curHp;
    public Image healthBarFill;

    void Start()
    {
        curHp = maxHealth;
    }

    public void TakeDamage(float dmg, Vector2 hitDir = default, float kb = 0f)
    {
        curHp -= dmg;

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = curHp / maxHealth;
        }

        // Odrzut przy trafieniu
        if (kb > 0f)
        {
            Rigidbody2D body = GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.AddForce(hitDir * kb, ForceMode2D.Impulse);
            }
        }

        if (curHp <= 0)
        {
            KillEnemy();
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            PlayerHealth plrHp = col.gameObject.GetComponent<PlayerHealth>();

            if (plrHp != null)
            {
                plrHp.TakeDamage(damageToPlayer);
            }

            if (diesOnContact)
            {
                KillEnemy();
            }
        }
    }

    void KillEnemy()
    {
        Destroy(gameObject);
    }
}