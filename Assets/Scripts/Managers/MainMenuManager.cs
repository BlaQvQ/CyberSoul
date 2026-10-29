using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Intro");
    }

    public void QuitGame()  
    {
        Debug.Log("Wychodzę z gry...");
        Application.Quit();
    }
}