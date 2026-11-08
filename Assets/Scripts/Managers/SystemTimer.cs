using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SystemTimer : MonoBehaviour
{
    [Header("Czas zegara")]
    public float timeLimitSeconds = 720f;
    public string hubScene = "Hub";

    [Header("UI - timer text")]
    public TextMeshProUGUI clockTextTimer;

    [Header("Koniec czasu")]
    public GameOverManager gameOverManager;

    private const float WarningTime = 30f;
    private float timeLeft;
    private bool timeRunning;

    private void Start()
    {
        timeRunning=true;
        timeLeft=timeLimitSeconds;
        if(CheckpointManager.Instance != null && CheckpointManager.Instance.levelLeftTime>0f)
        {
            timeLeft =CheckpointManager.Instance.levelLeftTime;
        }
        if(clockTextTimer!= null)
        {
            clockTextTimer.color=Color.white;
        }
    }

    private void Update()
    {
        if(timeRunning)
        {
            timeLeft=Mathf.Max(0f,timeLeft-Time.deltaTime);
            if(CheckpointManager.Instance!=null)
            {
                CheckpointManager.Instance.levelLeftTime=timeLeft;
            }
            UpdateClockTimerText();
            if(timeLeft<=0f)
            {
                TimeEnd();
            }
        }
    }

    private void UpdateClockTimerText()
    {
        if(clockTextTimer != null)
        {
            int seconds=(Mathf.FloorToInt(timeLeft));
            clockTextTimer.text=$"{seconds/60:00}:{seconds%60:00}";
            if(timeLeft<=WarningTime)
            {
                clockTextTimer.color = Color.red;
            }
            else
            {
                clockTextTimer.color=Color.white;
            }
        }
    }

    private void TimeEnd()
    {
        timeRunning = false;
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        if(checkpointManager!= null)
        {
            checkpointManager.savedDataPackets = 0;
            checkpointManager.savedHasBridgeKeyCard = false;
            System.Array.Fill(checkpointManager.savedPacketStatuses, PacketStatus.None);
            checkpointManager.hasCheckpoint = false;
            checkpointManager.bossDefeated = false;
            checkpointManager.isReturningFromMission = true;
        }
        if(gameOverManager!= null)  
        {
            gameOverManager.ShowGameOver();
        }
        else
        {
            SceneManager.LoadScene(hubScene);
        }
    }
}