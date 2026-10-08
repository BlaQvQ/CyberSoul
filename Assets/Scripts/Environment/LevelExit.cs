using UnityEngine;
using UnityEngine.SceneManagement; // Ta biblioteka jest absolutnie wymagana do zmiany scen!

public class LevelExit : MonoBehaviour
{
    [Header("Ustawienia Przejścia")]
    // Wpisz tutaj DOKŁADNĄ nazwę swojej sceny prosektorium (wielkość liter ma znaczenie)
    public string nextSceneName = "Hub";

    [Header("Podsumowanie Poziomu (Przyszłość)")]
    // Kiedy stworzysz interfejs ze statystykami, przeciągniesz go tutaj
    public GameObject statsUI;

    // Zmienna sprawdzająca, czy gracz stoi na trójkącie
    private bool isPlayerInRange = false;

    void Update()
    {
        // Sprawdzamy, czy gracz jest w strefie trójkąta i wciska klawisz 'E'
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TryExitLevel();
        }
    }

    // Alternatywa: Gracz może po prostu kliknąć myszką w trójkąt
    void OnMouseDown()
    {
        if (isPlayerInRange)
        {
            TryExitLevel();
        }
    }

    private void TryExitLevel()
    {
        // Jeśli przypisałeś w Inspektorze panel statystyk, włączamy go i zatrzymujemy grę
        if (statsUI != null)
        {
            statsUI.SetActive(true);

            // Zatrzymanie czasu (Time.timeScale = 0) sprawia, że wrogowie i gracz zamarzają, 
            // podczas gdy UI wciąż działa. Pamiętaj, aby przycisk "Dalej" na tym panelu 
            // wywoływał funkcję LoadNextLevel() poniżej, by przywrócić czas!
            Time.timeScale = 0f;
        }
        else
        {
            // Jeśli nie ma jeszcze panelu statystyk, od razu teleportujemy gracza
            LoadNextLevel();
        }
    }

    // Ta funkcja jest publiczna, abyś mógł ją w przyszłości podpiąć 
    // pod kliknięcie przycisku "Dalej" na ekranie statystyk.
    public void LoadNextLevel()
    {
        // Przywracamy normalny upływ czasu przed zmianą sceny
        Time.timeScale = 1f;

        // Sprawdzamy, czy Menedżer Checkpointów istnieje w grze, aby uniknąć błędów (NullReferenceException)
        if (CheckpointManager.Instance != null)
        {
            // Resetujemy flagę checkpointu na fałsz.
            // Dzięki temu, po załadowaniu Hubu, skrypt PlayerHealth przy starcie zignoruje teleportację
            // i nie rzuci Hakera w pustkę na podstawie starych współrzędnych z zakończonego poziomu.
            CheckpointManager.Instance.hasCheckpoint = false;
        }

        // Ładujemy nową scenę na podstawie podanej nazwy
        SceneManager.LoadScene(nextSceneName);
    }

    // Wykrywanie gracza wchodzącego na trójkąt
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("Jesteś na wyjściu. Naciśnij E lub kliknij w trójkąt!");
        }
    }

    // Wykrywanie gracza schodzącego z trójkąta
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}