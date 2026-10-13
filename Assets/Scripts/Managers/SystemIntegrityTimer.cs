using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SystemIntegrityTimer : MonoBehaviour
{
    [Header("Parametry Systemu")]
    public float timeLimitSeconds = 180f;
    public string hubSceneName = "Hub";

    [Header("Interfejs (UI)")]
    public TextMeshProUGUI timerText;

    [Header("Zarządzanie Porażką")]
    public GameOverManager gameOverManager;

    private float currentTime;
    private bool isTimerRunning = false;

    void Start()
    {
        currentTime = timeLimitSeconds;
        isTimerRunning = true;

        if (timerText != null) timerText.color = Color.white;
    }

    void Update()
    {
        if (isTimerRunning)
        {
            currentTime -= Time.deltaTime;

            if (currentTime <= 0)
            {
                currentTime = 0;
                UpdateTimerUI();
                EmergencyDisconnect();
            }
            else
            {
                UpdateTimerUI();
            }
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60F);
            int seconds = Mathf.FloorToInt(currentTime - (minutes * 60));

            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            if (currentTime <= 30f) timerText.color = Color.red;
            else timerText.color = Color.white;
        }
    }

    private void EmergencyDisconnect()
    {
        isTimerRunning = false;
        Debug.Log("KRYTYCZNY BŁĄD SYSTEMU: Czas minął! Tracisz wszystkie dane.");

        // NOWE: Bezwzględna utrata danych przy końcu czasu!
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.savedDataPackets = 0;
            // Oznaczamy powrót, aby w Hubie załadowało nas w prosektorium / fotelu
            CheckpointManager.Instance.isReturningFromMission = true;
        }

        if (gameOverManager != null)
        {
            // Ekran ostatecznej śmierci odpala się TYLKO tutaj
            gameOverManager.ShowGameOver();
        }
        else
        {
            SceneManager.LoadScene(hubSceneName);
        }
    }
}