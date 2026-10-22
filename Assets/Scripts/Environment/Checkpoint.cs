using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Wizualia (opcjonalnie)")]
    public SpriteRenderer spriteRenderer;
    public Sprite activeSprite;

    [Header("Gdzie odrodzić gracza? (Opcjonalnie)")]
    public Transform customSpawnPoint;

    private bool triggered = false;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            if (CheckpointManager.Instance != null)
            {
                Vector2 pos = customSpawnPoint != null ? customSpawnPoint.position : transform.position;
                CheckpointManager.Instance.SetCheckpoint(pos);
            }

            triggered = true;

            if (spriteRenderer != null && activeSprite != null)
            {
                spriteRenderer.sprite = activeSprite;
            }

            Debug.Log("Ostatni aktywny checkpoint nadpisany!");
        }
    }
}