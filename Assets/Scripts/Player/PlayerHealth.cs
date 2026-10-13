using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;
    public Image healthBarFill;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();

        if (CheckpointManager.Instance != null)
        {
            if (CheckpointManager.Instance.hasCheckpoint)
            {
                Debug.Log("Teleportuję gracza! Punkt: " + CheckpointManager.Instance.lastCheckpointPosition);
                transform.position = CheckpointManager.Instance.lastCheckpointPosition;
            }
        }
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= (int)damageAmount;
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
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.hasCheckpoint)
        {
            CheckpointManager.Instance.MovePlayerToCheatpoint(gameObject);
            currentHealth = maxHealth;
            UpdateHealthBar();
            gameObject.SetActive(true);

            // NOWE: Szukamy Bossa na scenie. Jeśli istnieje (jeszcze go nie zabiłeś), leczymy go do pełna!
            BossHealth boss = FindFirstObjectByType<BossHealth>();
            if (boss != null)
            {
                boss.ResetHealth();
            }
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void Die()
    {
        // Zwykła śmierć to teraz po prostu błyskawiczny teleport do checkpointu.
        // Nie pokazujemy ekranu Game Over!
        RespawnPlayer();
    }
}