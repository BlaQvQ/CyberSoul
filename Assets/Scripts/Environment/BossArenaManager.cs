using UnityEngine;

public class BossArenaManager : MonoBehaviour
{
    [Header("Obiekty na arenie")]
    public GameObject bossObject; 
    public GameObject bossHealthUI;
    public GameObject arenaBarriers;
    private bool isClosed = false;

    private void Start()   
    {
        if(bossObject !=null)
        {
            bossObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(CheckpointManager.Instance!=null && CheckpointManager.Instance.bossDefeated)
        {
            return;
        }

        if(collision.CompareTag("Player") && !isClosed)
        {
            isClosed = true;
            if(arenaBarriers!=null)
            {
                arenaBarriers.SetActive(true);
            }
            if(bossObject!= null)
            {
                bossObject.SetActive(true);
            }
            if (bossHealthUI != null) bossHealthUI.SetActive(true);
        }
    }

}