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
        // DODANY KOMENTARZ: Bezpiecznik sprawdzający stan gry.
        // Jeśli czas stoi w miejscu (ekran śmierci jest włączony), przerywamy wykonywanie kodu 
        // za pomocą 'return'. Dzięki temu gra zignoruje kod strzelania znajdujący się niżej.
        if (Time.timeScale == 0f) return;

        // GetMouseButton(0) różni się od GetMouseButtonDown(0) tym, 
        // że zwraca prawdę przez cały czas, gdy przycisk jest WCIŚNIĘTY, a nie tylko w momencie kliknięcia.
        if (Input.GetMouseButton(0)) 
        {
            // Time.time to wbudowany stoper Unity (czas od uruchomienia gry).
            // Sprawdzamy, czy obecny czas przekroczył już moment, w którym możemy oddać kolejny strzał.
            if (Time.time >= nextFireTime)
            {
                Shoot();

                // Ustawiamy nowy czas dla następnego strzału 
                // (obecny czas + nasz zdefiniowany interwał fireRate).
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
