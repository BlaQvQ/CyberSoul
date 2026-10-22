using UnityEngine;

public class NeuralDataPacket : MonoBehaviour
{
    [Header("Ustawienia Paczki")]
    public int packetIndex = 0;

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            PlayerInventory inv = col.GetComponent<PlayerInventory>();

            if (inv != null)
            {
                inv.AddDataPacket();

                // Zapisujemy status zebranej paczki jako nieuszkodzona
                if (CheckpointManager.Instance != null && packetIndex >= 0 && packetIndex < CheckpointManager.Instance.packetStatuses.Length)
                {
                    CheckpointManager.Instance.packetStatuses[packetIndex] = PacketStatus.Clean;
                }

                Destroy(gameObject);
            }
        }
    }
}