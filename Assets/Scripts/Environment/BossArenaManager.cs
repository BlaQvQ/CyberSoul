using UnityEngine;

public class BossArenaManager : MonoBehaviour
{
    [Header("Elementy Areny")]
    public GameObject arenaBarriers;
    public GameObject bossObject;

    [Header("Interfejs Użytkownika")]
    // Tutaj w Inspektorze przeciągnij swój BossHealthBar (lub cały GlobalUI_Canvas)
    public GameObject bossHealthUI;

    private bool arenaLocked = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !arenaLocked)
        {
            arenaLocked = true;

            if (arenaBarriers != null)
            {
                arenaBarriers.SetActive(true);
            }

            if (bossObject != null)
            {
                bossObject.SetActive(true);
            }

            // NOWE: Włączamy pasek zdrowia Bossa na ekranie
            if (bossHealthUI != null)
            {
                bossHealthUI.SetActive(true);
            }

            Debug.Log("Kwarantanna aktywna! Boss wkracza na arenę.");
        }
    }
}