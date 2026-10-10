using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Klucze i Dostęp")]
    public bool hasCard = false;

    [Header("Zebrane Dane (Dyskietki)")]
    public int collectedDataPackets = 0;

    // DODANY KOMENTARZ: Na start poziomu plecak gracza "synchronizuje się" z głównym serwerem (Menedżerem)
    void Start()
    {
        if (CheckpointManager.Instance != null)
        {
            collectedDataPackets = CheckpointManager.Instance.savedDataPackets;
        }
    }

    // Funkcja wywoływana z zewnątrz (przez samą dyskietkę) w momencie podniesienia.
    public void AddDataPacket()
    {
        collectedDataPackets++;

        // DODANY KOMENTARZ: Zapisujemy stan do "chmury", aby dane nie przepadły przy ładowaniu Hubu
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.savedDataPackets = collectedDataPackets;
        }

        Debug.Log("Pobrano fragment pamięci! Aktualna ilość paczek: " + collectedDataPackets);
    }

    public void ClearDataPackets()
    {
        collectedDataPackets = 0;

        // DODANY KOMENTARZ: Czyścimy również chmurę (przydatne, gdy zrobisz sklep w Hubie i sprzedasz dane)
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.savedDataPackets = 0;
        }
    }
}