using UnityEngine;

public class KillZone : MonoBehaviour
{
    public bool isDeadly=true; 
    private PlayerHealth playerInside;

    private void Update()
    {
        if(playerInside!= null && isDeadly)
        {
            playerInside.TakeDamage(999);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            playerInside = collider.GetComponent<PlayerHealth>();
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        { 
            playerInside=null;
        } 
    }

    private void OnTriggerStay2D(Collider2D collider)
    {
        if(playerInside==null && collider.CompareTag("Player"))
        {
            playerInside=collider.GetComponent<PlayerHealth>();
        }
    }
}