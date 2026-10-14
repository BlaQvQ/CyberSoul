using UnityEngine;

public class NeuralDataPacket : MonoBehaviour
{
    // WYJAŚNIENIE: Numer indeksu danej paczki (od 0 do 4). 
    // Przypisujesz go w Inspektorze Unity dla każdego obiektu paczki na scenie.
    [Header("Ustawienia Paczki")]
    public int packetIndex = 0;

    // WYJAŚNIENIE: OnTriggerEnter2D uruchomi się automatycznie dzięki temu, 
    // że w Inspektorze zaznaczyłeś pole "Is Trigger". 
    // Wymaga to również, aby gracz posiadał komponent Rigidbody2D.
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // WYJAŚNIENIE: Użycie CompareTag("Player") to świetna praktyka optymalizacyjna. 
        // Jest znacznie szybsze dla procesora niż ręczne sprawdzanie nazwy (np. collision.name == "Hacker").
        if (collision.CompareTag("Player"))
        {
            // WYJAŚNIENIE: Funkcja GetComponent to dość "ciężka" operacja. Wykonujesz ją dopiero 
            // po upewnieniu się, że obiekt to na pewno gracz (a nie np. przelatujący pocisk). 
            // To oszczędza zasoby komputera.
            PlayerInventory inventory = collision.GetComponent<PlayerInventory>();

            // WYJAŚNIENIE: Znakomite zabezpieczenie (null-check). Jeśli zapomnisz przypiąć skrypt 
            // PlayerInventory do postaci gracza w edytorze, paczka po prostu zignoruje kolizję, 
            // zamiast wyrzucić błąd krytyczny i zepsuć grę.
            if (inventory != null)
            {
                inventory.AddDataPacket();

                // WYJAŚNIENIE: Zapisujemy w globalnym menedżerze, że ta konkretna paczka została podniesiona
                // i ma status nieuszkodzonej (Clean).
                if (CheckpointManager.Instance != null && packetIndex >= 0 && packetIndex < CheckpointManager.Instance.packetStatuses.Length)
                {
                    CheckpointManager.Instance.packetStatuses[packetIndex] = PacketStatus.Clean;
                }

                // WYJAŚNIENIE: Destroy usuwa obiekt na stałe z obecnej sceny. 
                Destroy(gameObject);
            }
        }
    }
}