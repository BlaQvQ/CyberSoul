using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Ustawienia Przejścia")]
    public string nextSceneName = "Hub";

    [Header("Podsumowanie Poziomu (Przyszłość)")]
    public GameObject statsUI;

    private bool isPlayerInRange = false;

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TryExitLevel();
        }
    }

    void OnMouseDown()
    {
        if (isPlayerInRange)
        {
            TryExitLevel();
        }
    }

    private void TryExitLevel()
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
            // WYJAŚNIENIE: Ta jedna linijka mówi Menedżerowi Głównemu: 
            // "Zaraz załaduje się Hub, ale Haker wraca z misji, więc zrespawnuj go przy fotelu!"
            CheckpointManager.Instance.isReturningFromMission = true;

            // Resetujemy flagę checkpointu wewnątrz poziomu, żeby uniknąć teleportacji w pustkę
            CheckpointManager.Instance.hasCheckpoint = false;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("Jesteś na wyjściu. Naciśnij E lub kliknij w trójkąt!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}