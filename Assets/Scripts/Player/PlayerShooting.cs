using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    // Odnośnik do naszego Prefabu pocisku z dysku
    public GameObject bulletPrefab;

    // Odnośnik do miejsca, z którego ma wylecieć pocisk (nasza lufa)
    public Transform firePoint;

    // Siła (prędkość), z jaką wystrzelimy pocisk
    public float bulletForce = 20f;

    // Przerwa między strzałami w sekundach (im mniejsza wartość, tym szybciej strzela).
    public float fireRate = 0.2f;

    // Zmienna pomocnicza, która zapamiętuje, w której sekundzie gry będziemy mogli oddać kolejny strzał.
    private float nextFireTime = 0f;

    void Update()
    {
        // WYJAŚNIENIE: Przerywamy strzelanie jeśli gra jest zapauzowana LUB otwarty jest ekwipunek
        if (Time.timeScale == 0f) return;
        if (PauseMenu.isPaused) return;
        if (InventoryUIManager.isInventoryOpen) return; // <--- DODAJ TĘ LINIJKĘ

        if (Input.GetMouseButton(0))
        {
            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    void Shoot()
    {
        // 1. Klonujemy pocisk. 
        // Instantiate potrzebuje 3 rzeczy: Co sklonować? Gdzie to położyć? Jak to obrócić?
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // 2. Pobieramy komponent Rigidbody2D z nowo stworzonego pocisku, aby móc nim rzucić
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        // Zabezpieczenie na wypadek, gdyby pocisk nie miał Rigidbody2D.
        if (rb != null)
        {
            // 3. Nadajemy mu prędkość. 
            // firePoint.right oznacza "kierunek, w którym patrzy FirePoint" (względem jego obrotu).
            // ForceMode2D.Impulse dodaje natychmiastowe "kopnięcie" energii do obiektu.
            rb.AddForce(firePoint.right * bulletForce, ForceMode2D.Impulse);
        }
       
    }
}
