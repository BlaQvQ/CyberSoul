using System.Collections;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite activeSprite;
    public Transform spawnPoint;
    public float messageDisplayDuration = 2f;
    public GameObject checkpointMessage;
    private Coroutine showMessage;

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
            if(checkpointMessage!= null)
            {
                if(showMessage!=null)
                {
                    StopCoroutine(showMessage);
                }
                showMessage = StartCoroutine(ShowMessage());
            }
        }
        if(activeSprite!=null && spriteRenderer != null)
        {
            spriteRenderer.sprite=activeSprite;
        }
    }
    private IEnumerator ShowMessage()
    {
        checkpointMessage.SetActive(true);
        yield return new WaitForSeconds(messageDisplayDuration);
        checkpointMessage.SetActive(false);
        showMessage=null;
    }
}