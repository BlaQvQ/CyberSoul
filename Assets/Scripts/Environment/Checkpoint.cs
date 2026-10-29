using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite activeSprite;
    public Transform spawnPoint;

    void OnTriggerEnter2D(Collider2D collider)
    {
        if(!collider.CompareTag("Player"))
        {
            return;
        }
        if(CheckpointManager.Instance!=null)
        {
            Vector2 respawnPosition = transform.position;
            if(spawnPoint!=null)
            {
                respawnPosition = spawnPoint.position;
            }
            CheckpointManager.Instance.SetCheckpoint(respawnPosition);
        }
        if(activeSprite!=null && spriteRenderer != null)
        {
            spriteRenderer.sprite=activeSprite;
        }
    }
}