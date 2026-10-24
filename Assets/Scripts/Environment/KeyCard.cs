using UnityEngine;

public class KeyCard : MonoBehaviour
{
    void Start()
    {
        // Karta sprawdza TYLKO twardy zapis z checkpointa. Ignoruje stan bieżący, 
        // dzięki czemu zawsze pojawi się na mapie, jeśli gra nie została w porę zapisana.
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.savedHasCard)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();

            if (inventory != null)
            {
                inventory.hasCard = true;

                if (CheckpointManager.Instance != null)
                {
                    CheckpointManager.Instance.hasCard = true;
                }

                gameObject.SetActive(false);
            }
        }
    }
}