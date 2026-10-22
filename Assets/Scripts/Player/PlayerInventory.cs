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
            collectedDataPackets = CheckpointManager.Instance.savedDataPackets;
        }
    }

    public void AddDataPacket()
    {
        collectedDataPackets++;

        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.savedDataPackets = collectedDataPackets;
        }

        Debug.Log("Pobrano fragment pamięci! Aktualna ilość paczek: " + collectedDataPackets);
    }

    public void ClearDataPackets()
    {
        collectedDataPackets = 0;

        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.savedDataPackets = 0;
        }
    }
}