using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Klucze i Dostęp")]
    public bool hasCard = false;

    [Header("Zebrane Dane (Dyskietki)")]
    public int collectedDataPackets = 0;

    void Start()
    {
        if (CheckpointManager.Instance != null)
        {
            // 1. Zawsze ładujemy stan z twardego zapisu. 
            // Jeśli zginiesz przed jakimkolwiek checkpointem, wartością domyślną będzie po prostu brak klucza i 0 paczek.
            hasCard = CheckpointManager.Instance.savedHasCard;
            collectedDataPackets = CheckpointManager.Instance.savedDataPackets;

            // 2. Zerujemy "brudną" pamięć menedżera, która przetrwała restart sceny, 
            // dopasowując ją do wczytanego twardego zapisu.
            CheckpointManager.Instance.hasCard = CheckpointManager.Instance.savedHasCard;
            for (int i = 0; i < CheckpointManager.Instance.packetStatuses.Length; i++)
            {
                CheckpointManager.Instance.packetStatuses[i] = CheckpointManager.Instance.savedPacketStatuses[i];
            }
        }
    }

    public void AddDataPacket()
    {
        collectedDataPackets++;
        Debug.Log("Pobrano fragment pamięci! Aktualna ilość paczek: " + collectedDataPackets);
    }

    public void ClearDataPackets()
    {
        collectedDataPackets = 0;

        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.savedDataPackets = 0;
            CheckpointManager.Instance.savedHasCard = false;
            for (int i = 0; i < CheckpointManager.Instance.savedPacketStatuses.Length; i++)
            {
                CheckpointManager.Instance.savedPacketStatuses[i] = PacketStatus.None;
            }
        }
    }
}