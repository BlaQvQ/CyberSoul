using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("Boss: Zdrowie")]
    public float maxHealthBoss = 100f;
    private float currentHealthBoss;

    [Header("Boss: Interfejs UI")]
    public Slider healthSlider;
    public GameObject bossHealthUI;

    [Header("Wydarzenia po walce z Bossem")]
    public GameObject levelExitObject;
    public GameObject arenaDoors;

    [Header("Kolizja Bossa z Graczem")]
    public float collisionDamageToPlayer = 2f;

    private void OnEnable()
    {
        currentHealthBoss=maxHealthBoss;
        RefreshHpBar();
    }

    private void RefreshHpBar()
    {
        if(healthSlider != null)
        {
            healthSlider.value=currentHealthBoss / maxHealthBoss;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealthBoss -= damage;
        currentHealthBoss = Mathf.Max(currentHealthBoss, 0f);
        RefreshHpBar();

        if(currentHealthBoss <= 0f)
        {
            KillBoss();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth plHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if(plHealth != null)
            {
                plHealth.TakeDamage(collisionDamageToPlayer);
            }
        }
    }

    private void KillBoss()
    {
        if(bossHealthUI != null)
        {
            bossHealthUI.SetActive(false);
        }
        if(levelExitObject != null)
        {
            levelExitObject.SetActive(true);
        }
        if(arenaDoors!=null)
        {
            arenaDoors.SetActive(false);
        }

        if(CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.bossDefeated = true;
        }
        Destroy(gameObject);
    }

    //public void ResetHealth()
    //{
    //    currentHealthBoss=maxHealthBoss;
    //    RefreshHpBar();
    //}

}