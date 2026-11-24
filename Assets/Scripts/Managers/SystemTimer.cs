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

    

    public float warningTime = 360f;
    public float pulseTime = 60f;
    public float pulseSpeed = 6f;
    public float pulseScale = 0.15f;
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
            if(seconds<=warningTime)
            {
                clockTextTimer.color = Color.red;
                float pulse=1f;
                if(seconds<=pulseTime)
                {
                    pulse = 1f + pulseScale* Mathf.Abs(Mathf.Sin(Time.time*pulseSpeed));
                }
                clockTextTimer.rectTransform.localScale = Vector3.one * pulse;
            }
            else
            {
                clockTextTimer.color=Color.white;
                clockTextTimer.rectTransform.localScale = Vector3.one;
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
            checkpointManager.levelCompleted = true;
            System.Array.Fill(checkpointManager.packetStatuses, PacketStatus.None);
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