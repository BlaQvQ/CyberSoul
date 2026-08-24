using UnityEngine;
using UnityEngine.SceneManagement; // Biblioteka do zarządzania scenami (ładowanie poziomów)

public class GameOverManager : MonoBehaviour
{
    // Zmienna przechowująca nasz czarny ekran śmierci.
    // Dzięki dopiskowi "public", to pole pojawi się w Inspektorze w Unity.
    public GameObject gameOverPanel;

    // Funkcja wywoływana przez skrypt PlayerHealth w momencie, gdy Haker straci całe zdrowie.
    // To właśnie jej brakowało i to ona powodowała błąd w konsoli!
    public void ShowGameOver()
    {
        // Sprawdzamy, czy panel został przypisany w Inspektorze (zabezpieczenie przed błędem)
        if (gameOverPanel != null)
        {
            // Włączamy widoczność czarnego ekranu Game Over
            gameOverPanel.SetActive(true);
        }

        // Zatrzymujemy czas w grze (0 oznacza całkowite zamrożenie), 
        // aby wrogowie i gracz przestali się poruszać po śmierci.
        Time.timeScale = 0f;
    }

    // Funkcja wywoływana po kliknięciu przycisku "Zagraj ponownie" na ekranie śmierci
    public void RestartLevel()
    {
        // Odmrażamy czas w grze. Jest to konieczne, ponieważ po śmierci ustawiliśmy go na 0.
        // Bez tego nowo załadowana gra nadal byłaby zamrożona.
        Time.timeScale = 1f;

        // Pobieramy nazwę obecnej sceny i ładujemy ją od nowa (reset poziomu)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Funkcja wywoływana po kliknięciu przycisku "Menu Główne"
    public void GoToMenu()
    {
        // Odmrażamy czas również przed przejściem do menu głównego, 
        // aby np. animacje w menu działały poprawnie.
        Time.timeScale = 1f;

        // Ładujemy scenę z menu głównym. Upewnij się, że nazwa "MainMenu" zgadza się z nazwą Twojej sceny.
        SceneManager.LoadScene("MainMenu");
    }
}