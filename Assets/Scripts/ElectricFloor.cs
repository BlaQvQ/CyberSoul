using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ElectricFloor : MonoBehaviour
{
    [Header("Ustawienia Czasu (w sekundach)")]
    public float idleTime = 3f;      // Czas, gdy pułapka jest wyłączona i niewidzialna
    public float warningTime = 1f;   // Czas ostrzegawczego mignięcia przed porażeniem
    public float shockTime = 2f;     // Czas rażenia prądem

    [Header("Ustawienia Obrażeń")]
    public float damage = 1f;
    public float damageTickRate = 0.5f; // Co ile sekund pułapka rani kogoś, kto na niej stoi

    private SpriteRenderer sr;
    private bool isShocking = false;

    // Definicje kolorów (RGBA). Ostatnia wartość to przezroczystość (Alpha).
    private Color invisibleColor = new Color(0f, 0.5f, 1f, 0f);  // Niewidzialny
    private Color warningColor = new Color(0f, 0.5f, 1f, 0.3f);  // Jasnoniebieski, lekko widoczny
    private Color shockColor = new Color(0f, 1f, 1f, 0.8f);      // Jaskrawy Cyjan

    // Słownik zapamiętujący, kiedy dany obiekt ostatnio otrzymał obrażenia
    private Dictionary<Collider2D, float> nextDamageTimes = new Dictionary<Collider2D, float>();

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = invisibleColor;

        // Uruchamiamy nieskończoną pętlę (Corutine) zarządzającą cyklem pułapki
        StartCoroutine(TrapCycle());
    }

    IEnumerator TrapCycle()
    {
        while (true)
        {
            // FAZA 1: Niewidzialna
            isShocking = false;
            sr.color = invisibleColor;
            yield return new WaitForSeconds(idleTime);

            // FAZA 2: Ostrzeżenie
            sr.color = warningColor;
            yield return new WaitForSeconds(warningTime);

            // FAZA 3: Rażenie prądem
            isShocking = true;
            sr.color = shockColor;
            yield return new WaitForSeconds(shockTime);
        }
    }

    // Funkcja wywołuje się cały czas, gdy ktokolwiek stoi w strefie pułapki
    void OnTriggerStay2D(Collider2D collision)
    {
        if (!isShocking) return;

        // Jeśli obiekt wchodzi po raz pierwszy, dodajemy go do pamięci
        if (!nextDamageTimes.ContainsKey(collision))
        {
            nextDamageTimes[collision] = 0f;
        }

        // Sprawdzamy, czy minął już czas "odnowienia" obrażeń (np. 0.5s)
        if (Time.time >= nextDamageTimes[collision])
        {
            nextDamageTimes[collision] = Time.time + damageTickRate;

            // Zranienie WROGA
            if (collision.CompareTag("Enemy"))
            {
                EnemyHealth enemy = collision.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage, Vector2.zero, 0f); // Rażenie prądem nie ma odrzutu
                }
            }
            // Zranienie HAKERA
            else if (collision.CompareTag("Player"))
            {
                PlayerHealth player = collision.GetComponent<PlayerHealth>();
                if (player != null)
                {
                    player.TakeDamage(damage);
                }
            }
        }
    }

    // Gdy obiekt wyjdzie ze strefy, czyścimy jego stoper
    void OnTriggerExit2D(Collider2D collision)
    {
        if (nextDamageTimes.ContainsKey(collision))
        {
            nextDamageTimes.Remove(collision);
        }
    }
}