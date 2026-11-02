using UnityEngine;

public class BossArenaManager : MonoBehaviour
{
    [Header("Obiekty na arenie")]
    public GameObject bossObject; 
    public GameObject bossHealthUI;
    public GameObject arenaBarriers;
    private bool isClosed = false;
    //private Vector3 bossStartPosition;

    private void Start()   
    {
        if(bossObject !=null)
        {
            //bossStartPosition = bossObject.transform.position;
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

    //public void ResetArenaBoss()  
    //{
    //    if(CheckpointManager.Instance!=null && CheckpointManager.Instance.bossDefeated)   
    //    {
    //        return;
    //    }

    //    if(arenaBarriers !=null) 
    //    {
    //        arenaBarriers.SetActive(false);   
    //    }
    //    if (bossHealthUI!=null) 
    //    {
    //        bossHealthUI.SetActive(false);  
    //    }

    //    isClosed = false;
    //    if (bossObject != null) 
    //    {
    //        bossObject.SetActive(false);
    //        bossObject.transform.position = bossStartPosition;
    //    }
    //    EnemyHealth[] allEnemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
    //    foreach(EnemyHealth enemy in allEnemies)
    //    {
    //        if(Vector2.Distance(transform.position, enemy.transform.position) < 30f)
    //        {
    //            Destroy(enemy.gameObject);
    //        }
    //    }

    //    EnemySpawner[] allSpawners = FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None);
    //    foreach(EnemySpawner spawner in allSpawners)
    //    {
    //        if(Vector2.Distance(transform.position, spawner.transform.position) < 30f)
    //        {
    //            Destroy(spawner.gameObject);
    //        }
    //    }
    //}
}