using UnityEngine;

public class KeyCard : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Sprawdzamy, czy obiekt, który wszedł w kartę, ma tag "Player"
        if (other.CompareTag("Player"))
        {
            // Szukamy komponentu PlayerInventory na Hakerze
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();

            if (inventory != null)
            {
                // Zaznaczamy w ekwipunku, że gracz ma kartę
                inventory.hasCard = true;

                // Niszczymy obiekt karty ze sceny (znika z mapy)
                Destroy(gameObject);
            }
        }
    }
}