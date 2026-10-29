using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Ekran przegranej")]
    public GameObject gameOverPanel;
    [Header("Powrót")]
    public string hubScene = "Hub";


    public void ShowGameOver()
    {
        if(gameOverPanel!=null)
        {
            gameOverPanel.SetActive(true);
        }
        Time.timeScale=0f; 
    }

    public void ReturnToHub()
    {
        Time.timeScale=1f; 
        if(CheckpointManager.Instance!=null)
        {
            CheckpointManager.Instance.isReturningFromMission=true; 
        }  
        SceneManager.LoadScene(hubScene);  
    }
}