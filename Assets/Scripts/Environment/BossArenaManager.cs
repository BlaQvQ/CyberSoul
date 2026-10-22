using UnityEngine;

public class BossArenaManager : MonoBehaviour
{
    [Header("Elementy Areny")]
    public GameObject arenaBarriers;
    public GameObject bossObject;
    public GameObject bossHealthUI;

    private bool isClosed = false;
    private Vector3 bossStartPos;

    void Start()
    {
        if (bossObject != null)
        {
            bossStartPos = bossObject.transform.position;
            bossObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.bossDefeated)
        {
            return;
        }

        if (col.CompareTag("Player") && !isClosed)
        {
            isClosed = true;

            if (arenaBarriers != null) arenaBarriers.SetActive(true);
            if (bossObject != null) bossObject.SetActive(true);
            if (bossHealthUI != null) bossHealthUI.SetActive(true);

            Debug.Log("Kwarantanna aktywna! Boss wkracza na arenę.");
        }
    }

    public void ResetArena()
    {
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.bossDefeated)
        {
            return;
        }

        isClosed = false;

        if (arenaBarriers != null) arenaBarriers.SetActive(false);
        if (bossHealthUI != null) bossHealthUI.SetActive(false);

        if (bossObject != null)
        {
            bossObject.SetActive(false);
            bossObject.transform.position = bossStartPos;
        }

        EnemyHealth[] allEnemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        foreach (EnemyHealth enemy in allEnemies)
        {
            if (Vector2.Distance(transform.position, enemy.transform.position) < 30f)
            {
                Destroy(enemy.gameObject);
            }
        }

        EnemySpawner[] allSpawners = FindObjectsByType<EnemySpawner>(FindObjectsSortMode.None);
        foreach (EnemySpawner spawner in allSpawners)
        {
            if (Vector2.Distance(transform.position, spawner.transform.position) < 30f)
            {
                Destroy(spawner.gameObject);
            }
        }
    }
}