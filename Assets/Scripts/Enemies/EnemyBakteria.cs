using UnityEngine;

public class EnemyBakteria : MonoBehaviour
{
    [Header("Ustawienia Ruchu")]
    // Prędkość poruszania się Bakterii (zazwyczaj wolniejsza niż Wirus).
    public float speed = 1.5f;

    // Zasięg, w którym Bakteria się zatrzymuje i zaczyna strzelać.
    public float stoppingDistance = 6f;

    // Zasięg, przy którym Bakteria zaczyna uciekać (cofa się), gdy Haker podejdzie za blisko.
    public float retreatDistance = 4f;

    [Header("Ustawienia Ataku")]
    // Częstotliwość strzelania w sekundach (np. 2f oznacza strzał co 2 sekundy).
    public float fireRate = 2f;

    // Odwołanie do obiektu pocisku (musisz przeciągnąć swój prefab Bullet w Inspektorze).
    public GameObject bulletPrefab;

    // Punkt, z którego wylatuje pocisk (najlepiej stworzyć pusty obiekt na krawędzi sprite'a Bakterii).
    public Transform firePoint;

    // Wewnętrzny zegar, który pilnuje, kiedy można oddać następny strzał
    private float nextFireTime;

    // Zmienna przechowująca koordynaty Hakera.
    private Transform player;

    private void Start()
    {
        // Na starcie szukamy obiektu gracza po tagu i zapisujemy jego pozycję.
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        // Jeśli gracza nie ma na scenie, nie wykonujemy kodu, aby uniknąć błędów.
        if (player == null) return;

        // --- LOGIKA OBRACANIA SIĘ ---
        // Obliczamy kierunek od Bakterii do Hakera
        Vector2 lookDirection = player.position - transform.position;

        // Przeliczamy to na kąt i obracamy cały obiekt Bakterii
        float lookAngle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, lookAngle);

        // Obliczamy dokładną odległość między Bakterią a Hakerem.
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // --- LOGIKA PORUSZANIA SIĘ ---

        if (distanceToPlayer > stoppingDistance)
        {
            // Faza 1: Gracz jest daleko. Bakteria idzie w jego stronę.
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
        else if (distanceToPlayer < retreatDistance)
        {
            // Faza 3: Gracz podszedł za blisko. Bakteria cofa się (zwróć uwagę na ujemną prędkość: -speed).
            transform.position = Vector2.MoveTowards(transform.position, player.position, -speed * Time.deltaTime);
        }

        // Faza 2: Jeśli odległość jest pomiędzy retreatDistance a stoppingDistance, Bakteria po prostu stoi w miejscu.

        // --- LOGIKA STRZELANIA ---

        // Sprawdzamy, czy minął odpowiedni czas od ostatniego strzału 
        // ORAZ czy gracz jest w zasięgu wzroku/strzału (czyli blisko stoppingDistance).
        if (Time.time >= nextFireTime && distanceToPlayer <= stoppingDistance)
        {
            Shoot();
            // Resetujemy zegar, dodając czas oczekiwania (fireRate) do obecnego czasu gry.
            nextFireTime = Time.time + fireRate;
        }

        void Shoot()
        {
            // Obliczamy wektor kierunku - w którą stronę Bakteria musi "patrzeć", żeby strzelić w gracza.
            Vector2 direction = player.position - firePoint.position;

            // Przeliczamy ten kierunek na kąt w stopniach (matematyka Unity dla gier 2D).
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Tworzymy obrót na podstawie obliczonego kąta.
            Quaternion rotation = Quaternion.Euler(0, 0, angle);

            // Klonujemy prefab pocisku w miejscu lufy (firePoint) z odpowiednim obrotem.
            // Zakładamy, że Twój prefab "Bullet" ma własny skrypt, który po utworzeniu sam leci do przodu.
            Instantiate(bulletPrefab, firePoint.position, rotation);
        }
    }
}
