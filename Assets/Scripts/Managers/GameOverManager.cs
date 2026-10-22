using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    [Header("Ustawienia Powrotu")]
    public string hubSceneName = "Hub";

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("SYSTEM: Panel Game Over włączony.");
        }

        Time.timeScale = 0f;
    }

    public void ReturnToHub()
    {
        Time.timeScale = 1f;

        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.isReturningFromMission = true;
        }

        SceneManager.LoadScene(hubSceneName);
    }
}