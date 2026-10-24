using UnityEngine;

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

    [Header("Bieżący Ekwipunek (Globalny)")]
    public bool hasCard = false;
    public PacketStatus[] packetStatuses = new PacketStatus[5];

    [Header("Zapisany Ekwipunek (Pamięć Checkpointa)")]
    public bool savedHasCard = false;

    // PRZYWRÓCONA NAZWA ZMIENNEJ: Zabezpiecza inne skrypty przed błędami
    public int savedDataPackets = 0;
    public PacketStatus[] savedPacketStatuses = new PacketStatus[5];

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

        savedHasCard = hasCard;
        for (int i = 0; i < packetStatuses.Length; i++)
        {
            savedPacketStatuses[i] = packetStatuses[i];
        }

        // NOWY KOD: Użycie FindFirstObjectByType zamiast FindObjectOfType w celu usunięcia ostrzeżeń
        PlayerInventory inv = Object.FindFirstObjectByType<PlayerInventory>();
        if (inv != null)
        {
            savedDataPackets = inv.collectedDataPackets;
        }

        Debug.Log("Checkpoint zapisany na pozycji: " + pos);
    }

    public void MovePlayerToCheatpoint(GameObject plr)
    {
        if (hasCheckpoint && plr != null)
        {
            plr.transform.position = lastCheckpointPosition;

            hasCard = savedHasCard;
            for (int i = 0; i < packetStatuses.Length; i++)
            {
                packetStatuses[i] = savedPacketStatuses[i];
            }

            PlayerInventory inv = plr.GetComponent<PlayerInventory>();
            if (inv != null)
            {
                inv.hasCard = savedHasCard;
                inv.collectedDataPackets = savedDataPackets;
            }

            // NOWY KOD: Użycie FindObjectsByType w celu usunięcia ostrzeżeń
            KeyCard[] cards = Object.FindObjectsByType<KeyCard>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (KeyCard card in cards)
            {
                if (!savedHasCard) card.gameObject.SetActive(true);
            }

            NeuralDataPacket[] packets = Object.FindObjectsByType<NeuralDataPacket>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (NeuralDataPacket packet in packets)
            {
                if (packet.packetIndex >= 0 && packet.packetIndex < savedPacketStatuses.Length)
                {
                    if (savedPacketStatuses[packet.packetIndex] == PacketStatus.None)
                    {
                        packet.gameObject.SetActive(true);
                    }
                }
            }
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