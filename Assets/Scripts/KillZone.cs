using UnityEngine;

public class KillZone : MonoBehaviour
{
    public bool isLethal = true;
    private PlayerHealth playerInZone = null;

    private void Update()
    {
        if (playerInZone != null && isLethal)
        {
            playerInZone.TakeDamage(999);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = other.GetComponent<PlayerHealth>();
        }
    }

    // Dodatkowe zabezpieczenie: jeśli Unity zgubi moment wejścia, Stay go wyłapie
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && playerInZone == null)
        {
            playerInZone = other.GetComponent<PlayerHealth>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = null;
        }
    }
}