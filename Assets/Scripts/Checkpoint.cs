using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Wizualia (opcjonalnie)")]
    public SpriteRenderer spriteRenderer;
    public Sprite activeSprite;

    [Header("Gdzie odrodzić gracza? (Opcjonalnie)")]
    public Transform customSpawnPoint; // Nowe pole na punkt odrodzenia obok

    private bool isActivated = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        //if (isActivated) return;

        if (collision.CompareTag("Player"))
        {
            if (CheckpointManager.Instance != null)
            {
                // Jeśli przypisałeś punkt odrodzenia (np. obiekt obok), użyje go.
                // Jeśli go nie przypiszesz, bezpiecznie użyje środka samego checkpointu.
                Vector2 respawnPos = customSpawnPoint != null ? customSpawnPoint.position : transform.position;
                CheckpointManager.Instance.SetCheckpoint(respawnPos);
            }

            isActivated = true;

            if (spriteRenderer != null && activeSprite != null)
            {
                spriteRenderer.sprite = activeSprite;
            }

            Debug.Log("Ostatni aktywny checkpoint nadpisany!");
        }
    }
}