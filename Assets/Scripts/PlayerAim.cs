using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    // Zmienna przechowująca referencję do naszej kamery
    private Camera mainCamera;

    // Zmienna określająca minimalny dystans (martwą strefę).
    // Dzięki słówku 'public' możesz ją płynnie zmieniać w Inspektorze Unity!
    public float deadZone = 0.1f;

    void Start()
    {
        // Odnajdujemy Główną Kamerę na starcie
        mainCamera = Camera.main;
    }

    void Update()
    {
        // 1. Pobieramy pozycję kursora i zamieniamy ją na koordynaty w grze
        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);

        // 2. Zerujemy oś Z myszki oraz gracza, aby upewnić się, że mierzymy dystans idealnie na płasko w 2D
        mouseWorldPosition.z = 0f; 
        Vector3 currentPosition = transform.position;
        currentPosition.z = 0f;

        // 3. Obliczamy dokładną odległość między myszką a środkiem Twojego Hakera
        float distance = Vector3.Distance(mouseWorldPosition, currentPosition);

        // 4. Instrukcja warunkowa: obracamy grafikę TYLKO wtedy, gdy dystans jest większy niż martwa strefa
        if (distance > deadZone)
        {
            Vector3 direction = mouseWorldPosition - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
           
    }
}