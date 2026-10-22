using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("Zdrowie Bossa")]
    public float maxHealth = 50f;
    private float curHp;

    [Header("Interfejs UI")]
    public Slider healthSlider;
    public GameObject bossHealthUI;

    [Header("Wydarzenia po walce")]
    public GameObject levelExitObject;
    public GameObject arenaDoors;

    [Header("Kolizja z Graczem")]
    public float damageToPlayer = 2f;

    void OnEnable()
    {
        curHp = maxHealth;
        RefreshHpBar();
    }

    public void TakeDamage(float dmg, Vector2 hitDir = default, float kbForce = 0f)
    {
        curHp -= dmg;
        curHp = Mathf.Max(curHp, 0);

        RefreshHpBar();

        if (curHp <= 0)
        {
            KillBoss();
        }
    }

    private void RefreshHpBar()
    {
        if (healthSlider != null)
        {
            healthSlider.value = curHp / maxHealth;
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
        }
    }

    void KillBoss()
    {
        if (bossHealthUI != null) bossHealthUI.SetActive(false);
        if (levelExitObject != null) levelExitObject.SetActive(true);
        if (arenaDoors != null) arenaDoors.SetActive(false);

        // Zapisujemy informację o pokonaniu bossa w głównym menedżerze
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.bossDefeated = true;
        }

        Debug.Log("Boss Pokonany! Wrota otwarte.");
        Destroy(gameObject);
    }

    public void ResetHealth()
    {
        curHp = maxHealth;
        RefreshHpBar();
        Debug.Log("Zdrowie bossa zresetowane!");
    }
}