using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Funkcja podpinana pod przycisk "Zagraj" (Twój Button_Start)
    public void StartGame()
    {
        // WYJAŚNIENIE: Zmieniliśmy nazwę sceny. Teraz kliknięcie Play nie ładuje
        // od razu gry, tylko scenę wstępu fabularnego.
        SceneManager.LoadScene("Intro");
    }

    // Funkcja podpinana pod przycisk "Wyjdź" (Twój Button_Quit)
    public void QuitGame()
    {
        Debug.Log("Wychodzę z gry!");
        Application.Quit();
    }
}