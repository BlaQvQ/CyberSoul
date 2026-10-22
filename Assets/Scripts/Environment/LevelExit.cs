using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Ustawienia Przejścia")]
    public string nextSceneName = "Hub";

    [Header("Podsumowanie Poziomu (Przyszłość)")]
    public GameObject statsUI;

    private bool canExit = false;

    void Update()
    {
        if (canExit && Input.GetKeyDown(KeyCode.E))
        {
            TriggerExit();
        }
    }

    void OnMouseDown()
    {
        if (canExit)
        {
            TriggerExit();
        }
    }

    private void TriggerExit()
    {
        if (statsUI != null)
        {
            statsUI.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            LoadNextLevel();
        }
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;

        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.isReturningFromMission = true;
            CheckpointManager.Instance.hasCheckpoint = false;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            canExit = true;
            Debug.Log("Jesteś na wyjściu. Naciśnij E lub kliknij w trójkąt!");
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            canExit = false;
        }
    }
}