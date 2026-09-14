using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    // Prędkość, z jaką pocisk wroga będzie leciał w stronę Hakera.
    public float speed = 10f;

    // Obrażenia, jakie pocisk zada po trafieniu gracza.
    public float damage = 1f;

    // Czas (w sekundach), po którym pocisk zniknie, jeśli w nic nie uderzy.
    public float lifeTime = 3f;

    void Start()
    {
        // Pobieramy fizykę (Rigidbody2D) z naszego pocisku.
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        // Zabezpieczenie przed błędem.
        if (rb != null)
        {
            // W przeciwieństwie do Hakera, który używa "AddForce" (kopnięcia),
            // pociskowi wroga przypisujemy stałą prędkość (velocity).
            // transform.right oznacza "przód" obiektu - a ponieważ Bakteria
            // przy strzale obraca lufę w stronę gracza, pocisk poleci idealnie w cel.
            rb.linearVelocity = transform.right * speed;
        }

        // Uruchamiamy licznik samozniszczenia pocisku, aby nie zaśmiecać pamięci gry.
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Zmieniliśmy tag! Ten pocisk rani TYLKO obiekty z tagiem "Player" (Hakera).
        if (collision.gameObject.CompareTag("Player"))
        {
            // Pobieramy skrypt zdrowia Twojego Hakera.
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();

            // Jeśli trafiony obiekt faktycznie ma skrypt zdrowia, zadajemy obrażenia.
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }

        // Pocisk niszczy się przy każdym zderzeniu (z graczem, ścianą, osłoną itp.).
        Destroy(gameObject);
    }
}