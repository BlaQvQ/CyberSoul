using UnityEngine;

public class EnemyTurret : MonoBehaviour
{
    [Header("Ustawienia Ataku")]
    // Prefab pocisku (użyjemy tu Twojego BakteriaBullet).
    public GameObject bulletPrefab;

    // Miejsce, z którego wylatuje pocisk (lufa wieżyczki).
    public Transform firePoint;

    // NOWE: Dodaliśmy referencję do samej głowicy, która będzie się obracać.
    public Transform turretHead;

    // Przerwa między strzałami. 1.5f oznacza strzał co półtorej sekundy.
    public float fireRate = 1.5f;

    // Zasięg, w jakim wieżyczka aktywuje się i zaczyna celować w Hakera.
    public float attackRange = 10f;

    // Zmienna pomocnicza do odliczania czasu do następnego strzału.
    private float nextFireTime = 0f;

    // Zmienna przechowująca referencję do gracza.
    private Transform player;

    void Start()
    {
        // Na starcie gry wieżyczka sama szuka obiektu z tagiem "Player" włączonego na scenie.
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        // Jeśli nie ma gracza (np. zginął), przerywamy działanie funkcji.
        if (player == null) return;

        // Obliczamy odległość (tutaj nic się nie zmienia, mierzymy od bazy do gracza).
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            // --- LOGIKA CELOWANIA ---
            // ZMIANA: Obliczamy wektor kierunku z perspektywy głowicy, a nie całej bazy.
            Vector2 lookDirection = player.position - turretHead.position;
            float lookAngle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;

            // ZMIANA: Zamiast obracać transform (czyli całą wieżę z kolizatorem),
            // obracamy wyłącznie obiekt przypisany do turretHead.
            turretHead.rotation = Quaternion.Euler(0, 0, lookAngle);

            // --- LOGIKA STRZELANIA ---
            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    
    }

    void Shoot()
    {
        // Klonujemy pocisk wroga w miejscu i pod kątem lufy (FirePoint).
        // Resztą (lotem i zadawaniem obrażeń) zajmie się już sam skrypt EnemyBullet na pocisku!
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}