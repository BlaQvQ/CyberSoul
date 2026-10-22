using UnityEngine;
using UnityEngine.SceneManagement;

public enum PacketStatus
{
    None,
    Clean,
    Corrupted
}

public class CheckpointManager : MonoBehaviour
{
    [Header("Stan Misji")]
    public bool isMissionActive = false;

    [Header("Ekwipunek Globalny")]
    public int savedDataPackets = 0;
    public PacketStatus[] packetStatuses = new PacketStatus[5];

    public static CheckpointManager Instance;

    [Header("Zakończenia i Wybory")]
    public bool bossDefeated = false;
    public bool acceptedRebelOffer = false;
    public int achievedEnding = 0;
    public bool waitingForRebelDecision = false;

    [HideInInspector]
    public Vector2 lastCheckpointPosition;
    public bool hasCheckpoint = false;

    public bool isReturningFromMission = false;
    public Vector2 hubReturnPosition;
    public Vector3 chairReturnPosition;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetCheckpoint(Vector2 pos)
    {
        lastCheckpointPosition = pos;
        hasCheckpoint = true;
        Debug.Log("Checkpoint zapisany na pozycji: " + pos);
    }

    public void MovePlayerToCheatpoint(GameObject plr)
    {
        if (hasCheckpoint && plr != null)
        {
            plr.transform.position = lastCheckpointPosition;
        }
    }

    public int GetCorruptedCount()
    {
        int badCnt = 0;
        foreach (var st in packetStatuses)
        {
            if (st == PacketStatus.Corrupted) badCnt++;
        }
        return badCnt;
    }
}