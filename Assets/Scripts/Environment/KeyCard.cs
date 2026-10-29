using UnityEngine;

public class KeyCard : MonoBehaviour
{
    private void Start()
    {
        if(CheckpointManager.Instance!=null &&
            CheckpointManager.Instance.savedHasBridgeKeyCard)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(!collider.CompareTag("Player"))
        {
            return;
        }
        if(!collider.TryGetComponent(out PlayerInventory inventory))
        {
            return;
        }
        inventory.hasBridgeKeyCard=true;
        if(CheckpointManager.Instance!=null)
        {
            CheckpointManager.Instance.hasBridgeKeyCard = true;
        }
        gameObject.SetActive(false);
    }

}