using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Siła uderzenia pocisku (ile punktów zdrowia zabiera jedno trafienie).
    public float damage = 1f;

    // Czas w sekundach, po którym pocisk ulegnie samozniszczeniu (bezpiecznik).
    public float lifeTime = 3f;

    void Start()
    {
        // Funkcja Destroy z drugim parametrem ustala opóźnienie w sekundach.
        // Odpalamy to na samym starcie. Jeśli pocisk nie uderzy w absolutnie nic przez 3 sekundy, 
        // silnik automatycznie usunie go z pamięci, by zapobiec lagom i przeciążeniu gry.
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Sprawdzamy, czy uderzyliśmy w obiekt z tagiem "Enemy". 
        // WAŻNE: Upewnij się w Inspektorze Unity, że Twój obiekt Bossa również ma ustawiony Tag na "Enemy"!
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Najpierw sprawdzamy, czy trafiony cel to zwykły przeciwnik
            EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                // Obliczamy kierunek wektora od pocisku do trafionego wroga.
                // Funkcja .normalized sprowadza ten kierunek do wartości równej 1,
                // dzięki czemu kierunek nie modyfikuje samej siły odrzutu.
                Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;

                // Wywołujemy obrażenia i dodajemy parametry odrzutu (10f to duża siła).
                enemy.TakeDamage(damage, knockbackDirection, 10f);
            }

            // DODANE: Sprawdzamy, czy trafiony cel to przypadkiem Boss
            BossHealth boss = collision.gameObject.GetComponent<BossHealth>();
            if (boss != null)
            {
                // Obliczamy wektor odrzutu w ten sam sposób co wyżej.
                Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;

                // Wywołujemy obrażenia zdefiniowane w skrypcie BossHealth.
                // Zmniejszyłem siłę odrzutu (knockbackForce) na 0f. Boss to ogromny przeciwnik,
                // więc mały pocisk nie powinien nim rzucać po całej mapie. Możesz to jednak zmienić.
                boss.TakeDamage(damage, knockbackDirection, 0f);
            }
        }

        // Niezależnie od tego w co uderzy (ściana, wróg, Boss) - pocisk ulega zniszczeniu,
        // aby nie pchał obiektów i nie leciał dalej w nieskończoność.
        Destroy(gameObject);
    }
}