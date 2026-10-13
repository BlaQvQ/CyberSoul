using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Interfejs pauzy")]
    // Referencja do panelu, który ma się pojawiać po wciśnięciu ESC
    public GameObject pauseMenuUI;

    [Header("Ustawienia scen")]
    // Nazwa sceny z Twoim Menu Głównym
    public string mainMenuSceneName = "MainMenu";

    // Zmienna publiczna statyczna - dzięki temu inne skrypty (np. gracz) 
    // mogą sprawdzić czy gra jest zapauzowana (PauseMenu.isPaused)
    public static bool isPaused = false;

    void Start()
    {
        // Upewniamy się, że po załadowaniu poziomu pauza jest zawsze wyłączona
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
    }

    void Update()
    {
        // Nasłuchujemy wciśnięcia klawisza ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    // Funkcja wznawiająca grę (podpinana pod przycisk "Wznów")
    public void Resume()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
        Time.timeScale = 1f; // Przywracamy normalny upływ czasu
        isPaused = false;
    }

    // Funkcja zatrzymująca grę
    void Pause()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(true);
        }
        Time.timeScale = 0f; // Zatrzymujemy czas całkowicie
        isPaused = true;
    }

    // Funkcja wracająca do menu (podpinana pod przycisk "Powrót do Menu")
    public void LoadMenu()
    {
        // BARDZO WAŻNE: Musimy odmrozić czas przed zmianą sceny!
        // Inaczej Menu Główne i animacje w nim będą na zawsze zatrzymane.
        Time.timeScale = 1f;
        isPaused = false;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Funkcja wychodząca z gry (podpinana pod przycisk "Wyjdź")
    public void QuitGame()
    {
        Debug.Log("Wyłączanie gry..."); // Ten tekst pojawi się tylko w edytorze
        Application.Quit(); // To zadziała dopiero po zbudowaniu gry do pliku .exe
    }
}