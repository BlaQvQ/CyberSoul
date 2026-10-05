using UnityEngine;
using UnityEngine.SceneManagement;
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

        // SPRAWDZAMY, CO WIE GRA PRZY ODRODZENIU:
        // Ten kod uruchamia się zaraz po zresetowaniu poziomu (gdy Haker pojawia się na mapie).
        if (CheckpointManager.Instance != null)
        {
            // Jeśli menedżer istnieje, sprawdzamy, czy ma zapisaną flagę wejścia w checkpoint.
            if (CheckpointManager.Instance.hasCheckpoint)
            {
                Debug.Log("Teleportuję gracza! Punkt: " + CheckpointManager.Instance.lastCheckpointPosition);
                transform.position = CheckpointManager.Instance.lastCheckpointPosition;
            }
            else
            {
                Debug.Log("BŁĄD: Menedżer przeżył reset, ale nie ma zapisanej pozycji!");
            }
        }
        else
        {
            Debug.Log("BŁĄD KRYTYCZNY: Menedżer Checkpointów został zniszczony przy restarcie sceny!");
        }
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

    public void RespawnPlayer()
    {
        // Sprawdzamy czy mamy zapisany checkpoint
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.hasCheckpoint)
        {
            // Przenosimy gracza na pozycję checkpointu
            CheckpointManager.Instance.MovePlayerToCheatpoint(gameObject);

            // Przywracamy pełne zdrowie
            currentHealth = maxHealth;
            UpdateHealthBar();

            // Jeśli gracz był wyłączony lub ukryty, upewnij się że jest widoczny (opcjonalnie)
            gameObject.SetActive(true);
        }
        else
        {
            // Jeśli nie ma checkpointu, restartujemy scenę
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void Die()
    {
        if (gameOverManager != null)
        {
            gameOverManager.ShowGameOver(); // Wyświetla ekran GameOver
        }

        // Zamiast od razu niszczyć gracza, wywołujemy nasz respawn:
        RespawnPlayer();
    }
}