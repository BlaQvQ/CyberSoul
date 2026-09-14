using UnityEngine;
using UnityEngine.UI; // Ta biblioteka jest absolutnie wymagana, aby kod "widział" komponenty UI, takie jak Image!

public class EnemyHealth : MonoBehaviour
{
    // Maksymalne zdrowie wirusa. Używamy float (liczb zmiennoprzecinkowych), 
    // aby dzielenie do paska zdrowia było precyzyjne.
    public float maxHealth = 3f;

    // NOWE: Ile życia zabierze Hakerowi po bezpośrednim zderzeniu.
    public float damageToPlayer = 1f;

    // NOWE: Przełącznik określający, czy wróg ma zginąć po uderzeniu w gracza.
    // Domyślnie ustawiony na false, aby kolejni wrogowie nie wybuchali z automatu.
    public bool diesOnContact = false;

    // Aktualne zdrowie w danej chwili.
    private float currentHealth;

    // Referencja do naszego zielonego paska (HealthFill), którą przypiszemy w Inspektorze.
    public Image healthBarFill;

    void Start()
    {
        // Na start gry wirus ma pełne zdrowie.
        currentHealth = maxHealth;
    }

    // Dodaliśmy dwa nowe, opcjonalne parametry: kierunek uderzenia oraz siłę odrzutu.
    // Przypisanie im wartości domyślnych (Vector2.zero i 0f) sprawia, że jeśli coś 
    // rani wroga bez odrzutu (np. trucizna), kod nadal zadziała poprawnie.
    public void TakeDamage(float damageAmount, Vector2 hitDirection = default, float knockbackForce = 0f)
    {
        currentHealth -= damageAmount;

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHealth / maxHealth;
        }

        // NOWE: Jeśli siła odrzutu jest większa niż zero, odpychamy wroga.
        if (knockbackForce > 0f)
        {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Zerujemy obecny pęd wroga, żeby odrzut zawsze zadziałał z pełną mocą,
                // nawet jeśli wróg właśnie biegł z dużą prędkością w naszą stronę.
                rb.linearVelocity = Vector2.zero;

                // Dodajemy siłę (AddForce) w kierunku uderzenia (Impulse to natychmiastowe kopnięcie).
                rb.AddForce(hitDirection * knockbackForce, ForceMode2D.Impulse);
            }
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // NOWE: Funkcja wywoływana automatycznie, gdy wirus zderzy się z czymś fizycznym.
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Sprawdzamy, czy obiekt, w który wpadł wróg, to Haker.
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(damageToPlayer);
            }

            // NOWE: Niszczymy wroga po ataku TYLKO wtedy, 
            // gdy flaga diesOnContact jest zaznaczona w Inspektorze.
            if (diesOnContact == true)
            {
                Die();
            }
        }
    }

    void Die()
    {
        // Usuwamy wirusa ze sceny.
        Destroy(gameObject);
    }
}