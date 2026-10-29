using UnityEngine;

public enum PacketStatus
{
    None,
    Clean,
    Corrupted
}

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

    [Header("Misja")]
    public bool isMissionActive = false;

    [Header("Bieżący ekwipunek")]
    public bool hasBridgeKeyCard = false;
    public PacketStatus[] packetStatuses = new PacketStatus[5];

    [Header("Zapisany ekwipunek")]
    public bool savedHasBridgeKeyCard = false;
    public int savedDataPackets = 0;
    public PacketStatus[] savedPacketStatuses = new PacketStatus[5];

    [Header("Zakończenia i wybory")]
    public bool acceptedOrganizationOffer = false;
    public bool waitingForOrganizationDecision = false;
    public int achievedEnding = 0;
    public bool bossDefeated = false;

    public float levelLeftTime = 0f;
    public Vector2 lastCheckpointPosition;
    public bool hasCheckpoint = false;
    public bool levelCompleted = false;
    public bool isReturningFromMission = false;
    public Vector2 hubReturnPosition;
    public Vector3 chairReturnPosition;

    private void Awake()
    {
        if(Instance!=null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;  
        DontDestroyOnLoad(gameObject);
    }

    public void SetCheckpoint(Vector2 position)
    {
        lastCheckpointPosition = position;   
        hasCheckpoint = true;
        savedHasBridgeKeyCard = hasBridgeKeyCard;
        System.Array.Copy(packetStatuses, savedPacketStatuses, packetStatuses.Length);
        PlayerInventory playerInventory = Object.FindFirstObjectByType<PlayerInventory>();
        if (playerInventory != null)
        {
            savedDataPackets = playerInventory.collectedDataPackets;
        }
        //SaveInventory();
    }

    //public void SaveInventory()
    //{
    //    savedHasBridgeKeyCard = hasBridgeKeyCard;
    //    System.Array.Copy(packetStatuses, savedPacketStatuses, packetStatuses.Length);
    //    PlayerInventory playerInventory = Object.FindFirstObjectByType<PlayerInventory>();
    //    if(playerInventory!=null)
    //    {
    //        savedDataPackets = playerInventory.collectedDataPackets;
    //    }
    //}

    public void MovePlayerToCheckpoint(GameObject playerObj)
    {
        if(!hasCheckpoint || playerObj==null)
        {
            return;
        }
        playerObj.transform.position=lastCheckpointPosition;
        hasBridgeKeyCard = savedHasBridgeKeyCard;
        System.Array.Copy(savedPacketStatuses, packetStatuses, packetStatuses.Length);
        if(playerObj.TryGetComponent(out PlayerInventory inventory))
        {
            inventory.hasBridgeKeyCard = savedHasBridgeKeyCard;
            inventory.collectedDataPackets = savedDataPackets;
        }

        if(!savedHasBridgeKeyCard)
        {
            KeyCard[] cards=Object.FindObjectsByType<KeyCard>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach(KeyCard card in cards)
            {
                card.gameObject.SetActive(true);
            }
        }
        NeuralDataPacket[] packets = Object.FindObjectsByType<NeuralDataPacket>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach(NeuralDataPacket packet in packets)
        {
            int index =packet.packetIndex;
            if(index>=0&&index<savedPacketStatuses.Length && savedPacketStatuses[index] == PacketStatus.None)
            {
                packet.gameObject.SetActive(true);
            }
        }
    }

    public int GetCorruptedCount()
    {
        int count = 0;
        foreach(PacketStatus status in packetStatuses)
        {
            if(status==PacketStatus.Corrupted)
            {
                count++;
            }
        }
        return count;
    }
}