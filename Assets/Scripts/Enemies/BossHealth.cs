using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("Zdrowie Bossa")]
    public float maxHealth = 50f;
    private float currentHealth;

    [Header("Interfejs UI")]
    public Slider healthSlider;
    public GameObject bossHealthUI;

    [Header("Wydarzenia po walce")]
    public GameObject levelExitObject;

    // NOWE: Dodajemy miejsce na podpięcie wrót, które zablokowały arenę
    public GameObject arenaDoors;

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
        if (bossHealthUI != null) bossHealthUI.SetActive(false);
        if (levelExitObject != null) levelExitObject.SetActive(true);
        if (arenaDoors != null) arenaDoors.SetActive(false);

        // WYJAŚNIENIE: Zapisujemy w nieśmiertelnym menedżerze, że gracz zabił bossa.
        // Ta flaga przetrwa ładowanie sceny Hubu!
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.bossDefeated = true;
        }

        Debug.Log("Boss Pokonany! Wrota otwarte.");
        Destroy(gameObject);
    }
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        Debug.Log("Zdrowie bossa zresetowane!");
    }
}