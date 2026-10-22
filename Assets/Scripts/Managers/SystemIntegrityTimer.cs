using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SystemIntegrityTimer : MonoBehaviour
{
    [Header("Parametry Systemu")]
    public float timeLimitSeconds = 300f;
    public string hubSceneName = "Hub";

    [Header("Interfejs (UI)")]
    public TextMeshProUGUI timerText;

    [Header("Zarządzanie Porażką")]
    public GameOverManager gameOverManager;

    private float timeLeft;
    private bool counting = false;

    void Start()
    {
        timeLeft = timeLimitSeconds;
        counting = true;

        if (timerText != null) timerText.color = Color.white;
    }

    void Update()
    {
        if (counting)
        {
            timeLeft -= Time.deltaTime;

            if (timeLeft <= 0)
            {
                timeLeft = 0;
                RefreshClock();
                TimeOutFail();
            }
            else
            {
                RefreshClock();
            }
        }
    }

    private void RefreshClock()
    {
        if (timerText != null)
        {
            int min = Mathf.FloorToInt(timeLeft / 60F);
            int sec = Mathf.FloorToInt(timeLeft - (min * 60));

            timerText.text = string.Format("{0:00}:{1:00}", min, sec);

            if (timeLeft <= 30f) timerText.color = Color.red;
            else timerText.color = Color.white;
        }
    }

    private void TimeOutFail()
    {
        counting = false;
        Debug.Log("KRYTYCZNY BŁĄD SYSTEMU: Czas minął! Tracisz wszystkie dane.");

        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.savedDataPackets = 0;
            CheckpointManager.Instance.isReturningFromMission = true;
        }

        if (gameOverManager != null)
        {
            gameOverManager.ShowGameOver();
        }
        else
        {
            SceneManager.LoadScene(hubSceneName);
        }
    }
}