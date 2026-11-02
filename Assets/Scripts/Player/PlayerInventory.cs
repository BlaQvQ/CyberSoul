using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Czy gracz ma kartę do otwarcia mostu")]
    public bool hasBridgeKeyCard = false;

    [Header("Ilość zebranych dyskietek")]
    public int collectedDataPackets = 0;

    private void Start()
    {
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        if (checkpointManager != null)
        {
            hasBridgeKeyCard = checkpointManager.savedHasBridgeKeyCard;
            collectedDataPackets = checkpointManager.savedDataPackets;
            checkpointManager.hasBridgeKeyCard = checkpointManager.savedHasBridgeKeyCard;
            System.Array.Copy(checkpointManager.savedPacketStatuses, checkpointManager.packetStatuses, checkpointManager.packetStatuses.Length);

        }
    }

    public void AddDataPacket()
    {
        collectedDataPackets++;
    }

    //public void ClearDataPackets()
    //{
    //    collectedDataPackets = 0;

    //    if(CheckpointManager.Instance != null)
    //    {
    //        CheckpointManager.Instance.savedDataPackets = 0;
    //        CheckpointManager.Instance.savedHasBridgeKeyCard = false;
    //        System.Array.Fill(CheckpointManager.Instance.savedPacketStatuses, PacketStatus.None);
    //    }
    //}
}