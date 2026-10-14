using UnityEngine;
using UnityEngine.SceneManagement;

// DODANE: Typ określający 3 możliwe stany pojedynczej paczki danych
public enum PacketStatus
{
    None,        // Paczka nie została jeszcze zebrana (Brak paczki)
    Clean,       // Paczka zebrana i czysta (Nieuszkodzona)
    Corrupted    // Paczka zebrana, ale uszkodzona w trakcie analizy (Uszkodzona)
}

public class CheckpointManager : MonoBehaviour
{
    [Header("Stan Misji")]
    public bool isMissionActive = false;

    [Header("Ekwipunek Globalny")]
    public int savedDataPackets = 0;

    // DODANE: Tablica przechowująca indywidualny stan dla 5 paczek na scenie
    // WYJAŚNIENIE: Domyślnie każdy element ma wartość PacketStatus.None (Brak paczki)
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

    public void SetCheckpoint(Vector2 position)
    {
        lastCheckpointPosition = position;
        hasCheckpoint = true;
        Debug.Log("Checkpoint zapisany na pozycji: " + position);
    }

    public void MovePlayerToCheatpoint(GameObject player)
    {
        if (hasCheckpoint && player != null)
        {
            player.transform.position = lastCheckpointPosition;
        }
    }

    // DODANE: Pomocnicza funkcja zliczająca uszkodzone pakiety dla celów zakończenia gry
    public int GetCorruptedCount()
    {
        int count = 0;
        foreach (var status in packetStatuses)
        {
            if (status == PacketStatus.Corrupted) count++;
        }
        return count;
    }
}