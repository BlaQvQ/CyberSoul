using System.Collections.Generic; // Wymagane do korzystania z List (Listy wrogów)
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [Header("Ustawienia Pokoju")]
    // Tablica na nasze drzwi. Będziemy mogli przypisać ich tu dowolną ilość.
    public GameObject[] doors;

    // Szablon wirusa, którego chcemy wygenerować.
    public GameObject enemyPrefab;

    // Lista punktów, w których mogą pojawić się wirusy.
    public Transform[] spawnPoints;

    // Ilu wrogów ma pojawić się w tym pokoju.
    public int enemiesToSpawn = 5;

    // Zmienne pomocnicze, dzięki którym pokój "pamięta", w jakim jest stanie.
    private bool roomActivated = false;
    private bool roomCleared = false;

    // Lista przechowująca aktualnie żyjących wrogów na tej arenie.
    private List<GameObject> activeEnemies = new List<GameObject>();

    [Header("Zakończenie Poziomu (tylko dla ostatniego pokoju)")]
    // Zmienna przechowująca nasz ukryty punkt wyjścia (np. trójkąt/serwer).
    // Jeśli to nie jest ostatni pokój, po prostu zostawiamy to pole puste w Unity.
    public GameObject levelExitObject;

    // Funkcja wywoływana, gdy fizyczny obiekt zderzy się z naszym Triggerem.
    void OnTriggerEnter2D(Collider2D collision)
    {
        // Sprawdzamy, czy to na pewno Haker (musi mieć tag "Player") 
        // oraz czy pokój przypadkiem nie został już wcześniej aktywowany.
        if (collision.CompareTag("Player") && !roomActivated)
        {
            ActivateRoom();
        }
    }

    // Funkcja zamykająca gracza i startująca walkę.
    void ActivateRoom()
    {
        roomActivated = true;

        // 1. Zamykamy wszystkie przypisane drzwi pętlą.
        foreach (GameObject door in doors)
        {
            door.SetActive(true);
        }

        // 2. Tworzymy tymczasową "talię" punktów spawnu na podstawie naszych znaczników.
        List<Transform> availableSpawnPoints = new List<Transform>(spawnPoints);

        // 3. Generujemy ustaloną liczbę wirusów.
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            // Zabezpieczenie: jeśli braknie wolnych punktów, przerywamy pętlę.
            if (availableSpawnPoints.Count == 0) break;

            // Losujemy indeks z aktualnie dostępnej puli punktów.
            int randomIndex = Random.Range(0, availableSpawnPoints.Count);
            Transform chosenPoint = availableSpawnPoints[randomIndex];

            // Od razu usuwamy ten punkt z "talii", aby kolejny wirus go nie wylosował.
            availableSpawnPoints.RemoveAt(randomIndex);

            // Tworzymy wirusa w wybranym, unikalnym punkcie.
            GameObject newEnemy = Instantiate(enemyPrefab, chosenPoint.position, Quaternion.identity);

            // Dodajemy stworzonego wirusa do listy "żywych".
            activeEnemies.Add(newEnemy);
        }
    }

    // Funkcja Update odświeża się co każdą klatkę gry.
    void Update()
    {
        // Sprawdzamy stan tylko wtedy, gdy trwa walka (pokój aktywny, ale nie wyczyszczony).
        if (roomActivated && !roomCleared)
        {
            // Magiczna funkcja listy: automatycznie usuwa ze spisu wszystkie obiekty, 
            // które stały się "nullem" (czyli zostały fizycznie zniszczone przez Twój pocisk).
            activeEnemies.RemoveAll(enemy => enemy == null);

            // Jeśli po usunięciu zniszczonych wirusów na liście nie ma już nikogo (liczba wynosi 0)...
            if (activeEnemies.Count == 0)
            {
                // ...to znaczy, że Haker wygrał starcie! Otwieramy pokój.
                ClearRoom();
            }
        }
    }

    // Funkcja kończąca walkę i uwalniająca gracza.
    void ClearRoom()
    {
        roomCleared = true;

        // Otwieramy wszystkie drzwi (dezaktywujemy je).
        foreach (GameObject door in doors)
        {
            door.SetActive(false);
        }

        // --- NOWOŚĆ ---
        // Sprawdzamy, czy w edytorze przypisaliśmy jakiś obiekt końcowy.
        // Dzięki "!= null" gra nie wyrzuci błędu w zwykłych pokojach, gdzie tego nie dodamy.
        if (levelExitObject != null)
        {
            // Aktywujemy (pokazujemy na scenie) nasz punkt wyjścia.
            levelExitObject.SetActive(true);
        }
    }
}