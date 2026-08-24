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

    // Wbudowana funkcja Unity, która wywołuje się automatycznie w momencie,
    // gdy fizyczny Collider tego obiektu (pocisku) zderzy się z innym Colliderem.
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Sprawdzamy, czy trafiony obiekt posiada tag "Enemy".
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Próbujemy pobrać skrypt EnemyHealth z obiektu, w który właśnie uderzyliśmy.
            EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();

            // Jeśli obiekt faktycznie posiada ten skrypt (nie jest nullem), wywołujemy funkcję zadawania obrażeń.
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        // Bez względu na to, w co uderzył pocisk (wirus czy ściana pokoju), 
        // natychmiast niszczymy pocisk, aby nie przenikał przez przeszkody.
        // WAŻNE: Jeśli zderzenie nastąpi szybciej niż miną 3 sekundy, ta linijka usunie pocisk od razu,
        // a licznik z funkcji Start po prostu przestanie istnieć razem z obiektem.
        Destroy(gameObject);
    }
}