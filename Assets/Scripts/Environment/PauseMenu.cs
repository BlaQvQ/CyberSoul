using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Interfejs pauzy")]
    public GameObject pauseMenuUI;

    [Header("Ustawienia scen")]
    public string mainMenuSceneName = "MainMenu";

    public static bool isPaused = false;

    // Zmienna przechowująca referencję do skryptu ekwipunku
    private InventoryUIManager invManager;

    void Start()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }

        // Automatycznie szukamy menedżera ekwipunku na scenie przy starcie gry
        invManager = Object.FindFirstObjectByType<InventoryUIManager>();
    }

    void Update()
    {
        // Wykrywamy wciśnięcie klawisza ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // 1. Najpierw sprawdzamy, czy ekwipunek jest aktualnie otwarty
            if (InventoryUIManager.isInventoryOpen && invManager != null)
            {
                // Jeśli tak, zamykamy TYLKO ekwipunek wywołując jego publiczną metodę
                invManager.SwitchInvWindow();

                // Używamy return, aby przerwać dalsze wykonywanie kodu - gra nie zostanie zapauzowana
                return;
            }

            // 2. Jeśli ekwipunek był zamknięty, kod przechodzi dalej i normalnie obsługuje pauzę
            if (isPaused)
            {
                Resume();
            }
            else
            {
                FreezeGame();
            }
        }
    }

    public void Resume()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(false);
        }
        // Przywracamy normalny upływ czasu w grze
        Time.timeScale = 1f;
        isPaused = false;
    }

    void FreezeGame()
    {
        if (pauseMenuUI != null)
        {
            pauseMenuUI.SetActive(true);
        }
        // Zatrzymujemy czas w grze (pauza środowiska i postaci)
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void LoadMenu()
    {
        // Zawsze upewniamy się, że po wyjściu do menu czas znów płynie normalnie
        Time.timeScale = 1f;
        isPaused = false;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Wyłączanie gry...");
        Application.Quit();
    }
}