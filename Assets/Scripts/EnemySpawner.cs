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

    private Transform player;
    private float nextSpawnTime = 0f;
    private bool hasSpawnedInitialBurst = false;
    private List<GameObject> activeEnemies = new List<GameObject>();

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        activeEnemies.RemoveAll(enemy => enemy == null);

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= activationRange && activeEnemies.Count < maxEnemies)
        {
            if (hasSpawnedInitialBurst == false)
            {
                int amountToSpawn = Mathf.Min(initialBurstCount, maxEnemies);

                for (int i = 0; i < amountToSpawn; i++)
                {
                    SpawnEnemy();
                }

                hasSpawnedInitialBurst = true;
                nextSpawnTime = Time.time + spawnRate;
            }
            else if (Time.time >= nextSpawnTime)
            {
                SpawnEnemy();
                nextSpawnTime = Time.time + spawnRate;
            }
        }
    }

    void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject enemyToSpawn = enemyPrefabs[randomIndex];

        Vector3 finalSpawnPosition = spawnPoint.position;

        // Pętla próbuje do 10 razy znaleźć bezpieczne, puste miejsce na mapie.
        // Zapobiega to tworzeniu wroga wewnątrz ściany korytarza.
        for (int i = 0; i < 10; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * 1.5f;
            Vector3 potentialPosition = spawnPoint.position + new Vector3(randomOffset.x, randomOffset.y, 0f);

            // Skanujemy obszar w promieniu 0.3f wokół wylosowanego punktu.
            Collider2D hit = Physics2D.OverlapCircle(potentialPosition, 0.3f);

            // Jeśli niczego nie uderzyliśmy (null) ALBO uderzyliśmy w pułapkę (isTrigger), 
            // uznajemy, że miejsce jest bezpieczne do postawienia przeciwnika.
            if (hit == null || hit.isTrigger == true)
            {
                finalSpawnPosition = potentialPosition;
                break; // Znaleźliśmy dobre miejsce, przerywamy losowanie.
            }
        }

        GameObject newEnemy = Instantiate(enemyToSpawn, finalSpawnPosition, Quaternion.identity);
        activeEnemies.Add(newEnemy);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activationRange);
    }
}