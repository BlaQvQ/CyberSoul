using UnityEngine;
using UnityEngine.SceneManagement; // Ta biblioteka pozwala ładować inne poziomy!

public class MainMenuManager : MonoBehaviour
{
    // Funkcja podpinana pod przycisk "Zagraj"
    public void StartGame()
    {
        // Ważne: Wpisz tu dokładną nazwę swojej sceny z grą (np. "SampleScene" lub "Level_1")
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitGame()
    {
        Debug.Log("Wychodzę z gry!"); // Ten tekst pokaże się tylko w konsoli edytora
        Application.Quit(); // To wyłączy grę, gdy zostanie już zbudowana do pliku .exe
    }
}
