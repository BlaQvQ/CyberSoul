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
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                // NOWE: Obliczamy kierunek wektora od pocisku do trafionego wroga.
                // Funkcja .normalized sprowadza ten kierunek do wartości równej 1,
                // dzięki czemu kierunek nie modyfikuje samej siły odrzutu.
                Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;

                // Wywołujemy obrażenia i dodajemy parametry odrzutu. 
                // Wartość 10f to siła odrzutu - możesz ją dowolnie modyfikować!
                enemy.TakeDamage(damage, knockbackDirection, 10f);
            }
        }

        Destroy(gameObject);
    }
}