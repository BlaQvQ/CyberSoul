using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("Zdrowie Bossa")]
    public float maxHealth = 50f;
    private float currentHealth;

    [Header("Interfejs UI")]
    // Przeciągnij tutaj CAŁY obiekt BossHealthBar
    public Slider healthSlider;
    // Przeciągnij tutaj CAŁY obiekt BossHealthBar (by zniknął po walce)
    public GameObject bossHealthUI;

    [Header("Kolizja z Graczem")]
    public float damageToPlayer = 2f;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(float damageAmount, Vector2 hitDirection = default, float knockbackForce = 0f)
    {
        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(currentHealth, 0);

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            // Przekazujemy procent zdrowia (od 0 do 1) do Slidera
            healthSlider.value = currentHealth / maxHealth;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(damageToPlayer);
            }
        }
    }

    void Die()
    {
        if (bossHealthUI != null)
        {
            bossHealthUI.SetActive(false);
        }

        Debug.Log("Boss Pokonany!");
        Destroy(gameObject);
    }
}