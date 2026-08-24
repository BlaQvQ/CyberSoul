using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;
    public Image healthBarFill;
    public GameOverManager gameOverManager;
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    // WYJAŚNIENIE ZMIANY:
    // Całkowicie usunęliśmy stary blok OnCollisionEnter2D. Zamiast tego dodajemy tę nową funkcję.
    // Słowo 'public' jest tu kluczowe – sprawia, że skrypt EnemyHealth może wejść do tego skryptu
    // i uruchomić tę komendę z zewnątrz w momencie zderzenia.
    public void TakeDamage(float damageAmount)
    {
        // WYJAŚNIENIE: 
        // Skrypt wirusa wysyła obrażenia jako 'float' (ułamek), a Haker przechowuje życie jako 'int' (liczby całkowite).
        // Używamy rzutowania (int), aby bezpiecznie zamienić liczbę z powrotem na całkowitą.
        currentHealth -= (int)damageAmount;

        // Aktualizujemy wygląd paska po otrzymaniu ciosu.
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    void Die()
    {
        if (gameOverManager != null)
        {
            gameOverManager.ShowGameOver(); // Wyświetla ekran przed usunięciem gracza!
        }
        Destroy(gameObject); // Usuwa Hakera
    }
}