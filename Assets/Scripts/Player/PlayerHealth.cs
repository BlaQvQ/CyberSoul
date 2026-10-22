using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int hp;
    public Image healthBarFill;

    void Start()
    {
        hp = maxHealth;
        RefreshHpUI();

        if (CheckpointManager.Instance != null)
        {
            if (CheckpointManager.Instance.hasCheckpoint)
            {
                Debug.Log("Teleportuję gracza na pozycję: " + CheckpointManager.Instance.lastCheckpointPosition);
                transform.position = CheckpointManager.Instance.lastCheckpointPosition;
            }
        }
    }

    public void TakeDamage(float dmg)
    {
        hp -= (int)dmg;
        RefreshHpUI();

        if (hp <= 0)
        {
            OnDeath();
        }
    }

    void RefreshHpUI()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)hp / maxHealth;
        }
    }

    public void RespawnPlayer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnDeath()
    {
        RespawnPlayer();
    }
}