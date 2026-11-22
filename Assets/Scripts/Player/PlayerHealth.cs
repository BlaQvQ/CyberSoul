using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float fullHealth = 3f;
    public Image healthBarFill;
    private float currentHealth;
    private bool isDead = false;
    private DeathScreen deathScreen;

    private void Start()
    {
        currentHealth = fullHealth;
        UpdateHealthBar();
        deathScreen =Object.FindFirstObjectByType<DeathScreen>();

        if (CheckpointManager.Instance != null && CheckpointManager.Instance.hasCheckpoint)
        {
            transform.position = CheckpointManager.Instance.lastCheckpointPosition;
        }
    }

    public void TakeDamage(float damage)
    {
        if(isDead)
        {
            return;
        }
        currentHealth -= damage;
        UpdateHealthBar();

        if(currentHealth <= 0)
        {
            isDead = true;
            if(deathScreen != null)
            {
                deathScreen.Show();
            }
            else
            {
                RespawnPlayer();
            }
        }
    }

    void UpdateHealthBar()
    {
        if(healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHealth / fullHealth;
        }
    }

    public void RespawnPlayer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}