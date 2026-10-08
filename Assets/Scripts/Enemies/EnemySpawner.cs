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
    // Promień sprawdzania wolnego miejsca. Zwiększyłem go do 0.6f, aby upewnić się, że cała Bakteria się zmieści.
    public float checkRadius = 0.6f;
    // LayerMask pozwala nam sprecyzować, co gra ma traktować jako "ścianę".
    public LayerMask obstacleLayer;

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

        // Zmienna weryfikująca, czy faktycznie znaleźliśmy miejsce, w którym nie ma ściany.
        bool foundSafeSpot = false;

        // Zwiększyłem pętlę do 20 prób, aby dać skryptowi więcej szans na znalezienie luki.
        for (int i = 0; i < 20; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * 1.5f;
            Vector3 potentialPosition = spawnPoint.position + new Vector3(randomOffset.x, randomOffset.y, 0f);

            // KLUCZOWA ZMIANA: Dodajemy 'obstacleLayer'. Skaner ignoruje teraz inne obiekty (w tym samego spawnera)
            // i szuka wyłącznie kolizji ze ścianami/przeszkodami.
            Collider2D hit = Physics2D.OverlapCircle(potentialPosition, checkRadius, obstacleLayer);

            // Jeśli trafienie jest równe null, oznacza to całkowicie puste i bezpieczne miejsce na warstwie ścian.
            if (hit == null)
            {
                finalSpawnPosition = potentialPosition;
                foundSafeSpot = true;
                break;
            }
        }

        // Zabezpieczenie ostateczne: jeśli spawner leży w bardzo ciasnym kącie i po 20 próbach 
        // nie znalazł miejsca, po prostu rezygnuje z pojawienia przeciwnika w tym cyklu.
        // Zapobiega to wciskaniu go na siłę w tekstury.
        if (!foundSafeSpot)
        {
            Debug.LogWarning("Brak bezpiecznego miejsca, pomijam pojawienie się wroga.");
            return;
        }

        GameObject newEnemy = Instantiate(enemyToSpawn, finalSpawnPosition, Quaternion.identity);
        activeEnemies.Add(newEnemy);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activationRange);

        // Rysujemy dodatkowe zielone kółko w edytorze wokół punktu respawnu, 
        // abyś widział, jak duży obszar jest skanowany przed postawieniem wroga.
        if (spawnPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(spawnPoint.position, checkRadius);
        }
    }
}