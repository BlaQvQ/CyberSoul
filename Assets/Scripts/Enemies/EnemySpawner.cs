using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Co i gdzie tworzymy")]
    public GameObject[] enemyPrefabs;
    public Transform spawnPoint;

    [Header("Ustawienia Zasięgu i Czasu")]
    public float activationRange = 12f;
    public float spawnRate = 4f;

    [Header("Limity i Fale")]
    public int initialBurstCount = 4;
    public int maxEnemies = 6;

    [Header("Bezpieczne Pojawianie się")]
    public float checkRadius = 0.6f;
    public LayerMask obstacleLayer;

    private Transform plr;
    private float spawnTimer = 0f;
    private bool firstWaveDone = false;
    private List<GameObject> spawnedMobs = new List<GameObject>();

    void Start()
    {
        GameObject pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null)
        {
            plr = pObj.transform;
        }
    }

    void Update()
    {
        if (plr == null) return;

        // Czyszczenie listy z pokonanych wrogów
        spawnedMobs.RemoveAll(e => e == null);

        float dist = Vector2.Distance(transform.position, plr.position);

        if (dist <= activationRange && spawnedMobs.Count < maxEnemies)
        {
            if (!firstWaveDone)
            {
                int cnt = Mathf.Min(initialBurstCount, maxEnemies);

                for (int i = 0; i < cnt; i++)
                {
                    CreateMob();
                }

                firstWaveDone = true;
                spawnTimer = Time.time + spawnRate;
            }
            else if (Time.time >= spawnTimer)
            {
                CreateMob();
                spawnTimer = Time.time + spawnRate;
            }
        }
    }

    void CreateMob()
    {
        int rndIdx = Random.Range(0, enemyPrefabs.Length);
        GameObject prefab = enemyPrefabs[rndIdx];

        Vector3 spawnPos = spawnPoint.position;
        bool spotOk = false;

        // Szukamy wolnego miejsca bez kolizji ze ścianą (maksymalnie 20 prób)
        for (int i = 0; i < 20; i++)
        {
            Vector2 offset = Random.insideUnitCircle * 1.5f;
            Vector3 testPos = spawnPoint.position + new Vector3(offset.x, offset.y, 0f);

            Collider2D colCheck = Physics2D.OverlapCircle(testPos, checkRadius, obstacleLayer);

            if (colCheck == null)
            {
                spawnPos = testPos;
                spotOk = true;
                break;
            }
        }

        if (!spotOk)
        {
            Debug.LogWarning("Brak bezpiecznego miejsca, pomijam pojawienie się wroga.");
            return;
        }

        GameObject mob = Instantiate(prefab, spawnPos, Quaternion.identity);
        spawnedMobs.Add(mob);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activationRange);

        if (spawnPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(spawnPoint.position, checkRadius);
        }
    }
}