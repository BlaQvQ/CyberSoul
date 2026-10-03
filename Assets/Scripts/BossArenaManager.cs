using UnityEngine;

public class BossArenaManager : MonoBehaviour
{
    [Header("Elementy Areny")]
    public GameObject arenaBarriers;
    // Nowe pole, do którego podepniemy obiekt Bossa
    public GameObject bossObject;

    private bool arenaLocked = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !arenaLocked)
        {
            arenaLocked = true;

            // Zamykamy drzwi kwarantanny
            if (arenaBarriers != null)
            {
                arenaBarriers.SetActive(true);
            }

            // Budzimy Bossa do walki
            if (bossObject != null)
            {
                bossObject.SetActive(true);
            }

            Debug.Log("Kwarantanna aktywna! Boss wkracza na arenę.");
        }
    }
}