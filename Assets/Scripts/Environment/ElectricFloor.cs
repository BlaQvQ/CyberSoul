using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ElectricFloor : MonoBehaviour
{
    [Header("Ustawienia Czasu (w sekundach)")]
    public float idleTime = 3f;
    public float warningTime = 1f;
    public float shockTime = 2f;

    [Header("Ustawienia Obrażeń")]
    public float damage = 1f;
    public float damageTickRate = 0.5f;

    private SpriteRenderer rend;
    private bool activeShock = false;

    private Color colOff = new Color(0f, 0.5f, 1f, 0f);
    private Color colWarn = new Color(0f, 0.5f, 1f, 0.3f);
    private Color colOn = new Color(0f, 1f, 1f, 0.8f);

    private Dictionary<Collider2D, float> dmgTimers = new Dictionary<Collider2D, float>();

    void Start()
    {
        rend = GetComponent<SpriteRenderer>();
        rend.color = colOff;

        StartCoroutine(FloorLoop());
    }

    IEnumerator FloorLoop()
    {
        while (true)
        {
            // Wyłączona pułapka
            activeShock = false;
            rend.color = colOff;
            yield return new WaitForSeconds(idleTime);

            // Faza ostrzeżenia
            rend.color = colWarn;
            yield return new WaitForSeconds(warningTime);

            // Aktywne rażenie prądem
            activeShock = true;
            rend.color = colOn;
            yield return new WaitForSeconds(shockTime);
        }
    }

    void OnTriggerStay2D(Collider2D col)
    {
        if (!activeShock) return;

        if (!dmgTimers.ContainsKey(col))
        {
            dmgTimers[col] = 0f;
        }

        if (Time.time >= dmgTimers[col])
        {
            dmgTimers[col] = Time.time + damageTickRate;

            if (col.CompareTag("Enemy"))
            {
                EnemyHealth enHp = col.GetComponent<EnemyHealth>();
                if (enHp != null)
                {
                    enHp.TakeDamage(damage, Vector2.zero, 0f);
                }
            }
            else if (col.CompareTag("Player"))
            {
                PlayerHealth plrHp = col.GetComponent<PlayerHealth>();
                if (plrHp != null)
                {
                    plrHp.TakeDamage(damage);
                }
            }
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (dmgTimers.ContainsKey(col))
        {
            dmgTimers.Remove(col);
        }
    }
}