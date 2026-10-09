using UnityEngine;

public class NeuralDataPacket : MonoBehaviour
{
    // Funkcja wbudowana w Unity, odpala się, gdy ktoś wejdzie w strefę Is Trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Sprawdzamy, czy obiekt, który nas dotknął, to na pewno Haker
        if (collision.CompareTag("Player"))
        {
            // 2. Próbujemy pobrać skrypt ekwipunku z obiektu, który nas dotknął
            PlayerInventory inventory = collision.GetComponent<PlayerInventory>();

            // 3. Zabezpieczenie: jeśli obiekt faktycznie ma ten skrypt (nie jest nullem)
            if (inventory != null)
            {
                // Wywołujemy funkcję dodającą dyskietkę do wirtualnego plecaka
                inventory.AddDataPacket();

                // Niszczymy obiekt dyskietki ze sceny (znika z mapy po podniesieniu)
                Destroy(gameObject);
            }
        }
    }
}