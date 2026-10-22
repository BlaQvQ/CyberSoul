using UnityEngine;

public class KillZone : MonoBehaviour
{
    public bool isLethal = true;
    private PlayerHealth plrInside = null;

    private void Update()
    {
        if (plrInside != null && isLethal)
        {
            plrInside.TakeDamage(999);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrInside = col.GetComponent<PlayerHealth>();
        }
    }

    private void OnTriggerStay2D(Collider2D col)
    {
        if (col.CompareTag("Player") && plrInside == null)
        {
            plrInside = col.GetComponent<PlayerHealth>();
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrInside = null;
        }
    }
}