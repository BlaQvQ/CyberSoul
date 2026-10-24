using UnityEngine;

public class NeuralDataPacket : MonoBehaviour
{
    [Header("Ustawienia Paczki")]
    public int packetIndex = 0;

    void Start()
    {
        // Analogicznie do klucza - paczka uzależnia swoje zniknięcie wyłącznie 
        // od niepodważalnego, zapisanego postępu misji, naprawiając konflikt startowy.
        if (CheckpointManager.Instance != null && packetIndex >= 0 && packetIndex < CheckpointManager.Instance.savedPacketStatuses.Length)
        {
            if (CheckpointManager.Instance.savedPacketStatuses[packetIndex] != PacketStatus.None)
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            PlayerInventory inv = col.GetComponent<PlayerInventory>();

            if (inv != null)
            {
                inv.AddDataPacket();

                if (CheckpointManager.Instance != null && packetIndex >= 0 && packetIndex < CheckpointManager.Instance.packetStatuses.Length)
                {
                    CheckpointManager.Instance.packetStatuses[packetIndex] = PacketStatus.Clean;
                }

                gameObject.SetActive(false);
            }
        }
    }
}