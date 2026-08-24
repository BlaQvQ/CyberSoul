using UnityEngine;
using UnityEngine.UI; // Ta biblioteka jest absolutnie wymagana, aby kod "widział" komponenty UI, takie jak Image!

public class EnemyHealth : MonoBehaviour
{
    // Maksymalne zdrowie wirusa. Używamy float (liczb zmiennoprzecinkowych), 
    // aby dzielenie do paska zdrowia było precyzyjne.
    public float maxHealth = 3f;

    // NOWE: Ile życia zabierze Hakerowi po bezpośrednim zderzeniu.
    public float damageToPlayer = 1f;

    // Aktualne zdrowie w danej chwili.
    private float currentHealth;

    // Referencja do naszego zielonego paska (HealthFill), którą przypiszemy w Inspektorze.
    public Image healthBarFill;

    void Start()
    {
        // Na start gry wirus ma pełne zdrowie.
        currentHealth = maxHealth;
    }

    // Ta publiczna funkcja będzie wywoływana przez pocisk w momencie uderzenia.
    public void TakeDamage(float damageAmount)
    {
        // Odejmujemy otrzymane obrażenia od aktualnego zdrowia.
        currentHealth -= damageAmount;

        // Zabezpieczenie: sprawdzamy, czy przypisaliśmy pasek w Inspektorze, aby uniknąć błędów.
        if (healthBarFill != null)
        {
            // Aktualizujemy pasek. fillAmount przyjmuje wartości od 0 do 1.
            // Dzieląc np. 2 przez 3, otrzymujemy 0.66, co idealnie wypełnia pasek w 66%.
            healthBarFill.fillAmount = currentHealth / maxHealth;
        }

        // Jeśli zdrowie spadnie do zera lub poniżej, niszczymy obiekt.
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // NOWE: Funkcja wywoływana automatycznie, gdy wirus zderzy się z czymś fizycznym.
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Sprawdzamy, czy obiekt, w który wpadł wirus, to Haker (musi mieć tag "Player").
        if (collision.gameObject.CompareTag("Player"))
        {
            // Próbujemy pobrać skrypt zdrowia Hakera. 
            // UWAGA: Zmień 'PlayerHealth' na taką nazwę, jaką nosi skrypt życia Twojego Hakera!
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();

            // Jeśli Haker posiada skrypt zdrowia, zadajemy mu obrażenia.
            if (player != null)
            {
                player.TakeDamage(damageToPlayer);
            }

            // Niszczymy wirusa po ataku, by zniknął ze sceny (zachowanie kamikadze).
            Die();
        }
    }

    void Die()
    {
        // Usuwamy wirusa ze sceny.
        Destroy(gameObject);
    }
}