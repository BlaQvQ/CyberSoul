using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    [Header("Miejsce docelowe (drugie drzwi)")]
    public Transform destination; // Zmienna przechowująca punkt na mapie, do którego drzwi mają wyrzucić gracza

    private bool isPlayerInZone = false;
    private GameObject player;

    void Update()
    {
        // Sprawdzamy, czy gracz stoi w strefie drzwi i czy wcisnął klawisz akcji (E)
        if (isPlayerInZone && Input.GetKeyDown(KeyCode.E))
        {
            if (destination != null)
            {
                // 1. Błyskawiczna teleportacja postaci na pozycję drugich drzwi
                player.transform.position = destination.position;

                // 2. Wymuszenie szybkiego tranzytu kamery (tzw. Camera Snap)
                // Pobieramy główną kamerę (Camera.main) i natychmiast przypisujemy jej nową pozycję gracza (X i Y).
                // Oś Z kamery zostawiamy bez zmian (Camera.main.transform.position.z), aby kamera nie wpadła w ziemię i nadal widziała scenę 2D z góry.
                Camera.main.transform.position = new Vector3(destination.position.x, destination.position.y, Camera.main.transform.position.z);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Wykrywamy wejście obiektu w strefę. Używamy Tagu "Player", aby mieć pewność, że to Haker, a nie np. pocisk
        if (collision.CompareTag("Player"))
        {
            isPlayerInZone = true; // Zaznaczamy w pamięci skryptu, że gracz ma prawo użyć drzwi
            player = collision.gameObject; // Pobieramy i zapisujemy referencję do gracza, by móc na nim operować podczas teleportacji
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Kiedy gracz opuszcza strefę drzwi (zmienia zdanie i odchodzi)
        if (collision.CompareTag("Player"))
        {
            isPlayerInZone = false; // Blokujemy możliwość teleportacji
            player = null; // Czyścimy pamięć skryptu o graczu
        }
    }
}