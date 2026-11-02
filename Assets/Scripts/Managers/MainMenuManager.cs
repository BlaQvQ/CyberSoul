using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        if(CheckpointManager.Instance!=null)
        {
            Destroy(CheckpointManager.Instance.gameObject);
            CheckpointManager.Instance=null;
        }
        SceneManager.LoadScene("Intro");
    }

    public void QuitGame()  
    {
        Debug.Log("Wychodzę z gry...");
        Application.Quit();
    }
}