using UnityEngine;

public class NeuralDataPacket : MonoBehaviour
{
    [Header("Dyskietka - numer dyskietki")]
    public int packetIndex = 0;

    private void Start()
    {
        CheckpointManager manager = CheckpointManager.Instance;
        if(manager!=null && IndexValid(manager.savedPacketStatuses) &&
            manager.savedPacketStatuses[packetIndex] != PacketStatus.None)
        {
            gameObject.SetActive(false);
        }
    }

    private bool IndexValid(PacketStatus[] statuses)
    {
        return packetIndex >= 0 && packetIndex < statuses.Length;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(!collider.CompareTag("Player"))
        {
            return;
        }
        if(!collider.TryGetComponent(out PlayerInventory inventory))
        {
            return;
        }

        inventory.AddDataPacket();
        CheckpointManager manager = CheckpointManager.Instance;
        if (manager != null && IndexValid(manager.packetStatuses))
        {
            manager.packetStatuses[packetIndex] = PacketStatus.Clean;
        }
        gameObject.SetActive(false);
    }
}