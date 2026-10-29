using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Wygląd i miejsce pojawienia się wroga")]
    public GameObject[] enemyPrefabs;
    public Transform spawnPoint;

    [Header("Zasięg oraz czas pojawiania się wrogów ")]
    public float spawnActivationRadius = 12f;
    public float spawnInterval = 4f;

    [Header("Limit maksymalny wrogów oraz limit początkowej fali")]
    public int maxEnemies = 6;
    public int initialEnemiesCount = 4;


    public float checkRadius = 0.6f;
    public LayerMask checkLayer;

    private List<GameObject> spawnedEnemies = new List<GameObject>();
    private Transform player;
    private float nextSpawnTime = 0f;
    private const int MaxAttemptsToSpawn = 20;
    private const float SpawnThrowDistance = 1.5f;
    private bool firstWaveSpawned = false;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if(playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        if(player != null)
        {
            spawnedEnemies.RemoveAll(enemy => enemy == null);
            bool playerInRange = Vector2.Distance(transform.position, player.position) <= spawnActivationRadius;
            if(!playerInRange || spawnedEnemies.Count >= maxEnemies)
            {
                return;
            }
            if (!firstWaveSpawned)
            {
                int enemyCount = Mathf.Min(initialEnemiesCount, maxEnemies);
                for (int i = 0; i < enemyCount; i++)
                {
                    CreateEnemy();
                }
                firstWaveSpawned = true;
                nextSpawnTime = Time.time + spawnInterval;
            }
            else if (Time.time >= nextSpawnTime)
            {
                CreateEnemy();
                nextSpawnTime = Time.time + spawnInterval;
            }
        }
    }

    private void CreateEnemy()
    {
        GameObject enPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        for(int i = 0; i<MaxAttemptsToSpawn;i++)
        {
            Vector3 candidatePosition = spawnPoint.position + (Vector3)(Random.insideUnitCircle * SpawnThrowDistance);
            if(!Physics2D.OverlapCircle(candidatePosition, checkRadius, checkLayer) && !Physics2D.Linecast(spawnPoint.position,candidatePosition,checkLayer))
            {
                spawnedEnemies.Add(Instantiate(enPrefab, candidatePosition, Quaternion.identity));
                return;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnActivationRadius);

        if(spawnPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(spawnPoint.position, checkRadius);
        }
    }
}