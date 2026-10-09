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

    // NOWE: Referencja do menedżera ekranu śmierci
    [Header("Zarządzanie Porażką")]
    public GameOverManager gameOverManager;

    private float currentTime;
    private bool isTimerRunning = false;

    void Start()
    {
        currentTime = timeLimitSeconds;
        isTimerRunning = true;

        if (timerText != null)
        {
            timerText.color = Color.white;
        }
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
            // DODANY KOMENTARZ: Matematyka sekund została naprawiona (dodane mnożenie)
            int seconds = Mathf.FloorToInt(currentTime - (minutes * 60));

            // Aktualizujemy same cyfry
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            // DODANY KOMENTARZ: Bezpośrednia manipulacja kolorem komponentu UI
            if (currentTime <= 30f)
            {
                timerText.color = Color.red;
            }
            else
            {
                timerText.color = Color.white; // Reset do koloru domyślnego
            }
        }
    }

    private void EmergencyDisconnect()
    {
        isTimerRunning = false;
        Debug.Log("KRYTYCZNY BŁĄD SYSTEMU: Czas minął!");

        // ZMIANA: Zamiast od razu ładować scenę, wywołujemy ekran Game Over
        if (gameOverManager != null)
        {
            gameOverManager.ShowGameOver();
        }
        else
        {
            // Zabezpieczenie, gdybyś zapomniał podpiąć skrypt w edytorze
            if (CheckpointManager.Instance != null) CheckpointManager.Instance.isReturningFromMission = true;
            SceneManager.LoadScene(hubSceneName);
        }
    }
}