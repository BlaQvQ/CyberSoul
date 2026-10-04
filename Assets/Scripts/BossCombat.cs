using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossCombat : MonoBehaviour
{
    [Header("Główne Ustawienia Ataku")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public float attackCooldown = 3f;

    [Header("Atak 360 Stopni")]
    public int projectiles360 = 12;

    [Header("Atak Wachlarzem (Shotgun)")]
    public int projectilesShotgun = 5;
    public float spreadAngle = 60f;

    [Header("Rzucanie Spawnerami")]
    public GameObject spawnerPrefab;
    // Czas pomiędzy kolejnymi wyrzutami (np. 60 dla jednej minuty)
    public float spawnerCooldown = 10f;
    public float throwSpeed = 12f;

    // NOWE: Maksymalna ilość spawnerów rzuconych przez Bossa, które mogą jednocześnie istnieć na mapie
    public int maxActiveSpawners = 2;
    // NOWE: Lista pamiętająca wyrzucone spawenery
    private List<GameObject> activeSpawners = new List<GameObject>();

    private Transform player;
    private bool isAttacking = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        StartCoroutine(ThrowSpawnersRoutine());
    }

    void Update()
    {
        if (player == null || isAttacking) return;

        StartCoroutine(PerformRandomAttack());
    }

    private IEnumerator PerformRandomAttack()
    {
        isAttacking = true;

        int attackType = Random.Range(0, 2);

        if (attackType == 0)
        {
            Fire360();
        }
        else
        {
            FireShotgun();
        }

        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    private void Fire360()
    {
        float angleStep = 360f / projectiles360;
        float currentAngle = 0f;

        for (int i = 0; i < projectiles360; i++)
        {
            Quaternion rotation = Quaternion.Euler(0, 0, currentAngle);
            Instantiate(bulletPrefab, firePoint.position, rotation);
            currentAngle += angleStep;
        }
    }

    private void FireShotgun()
    {
        Vector2 directionToPlayer = player.position - firePoint.position;
        float baseAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle - (spreadAngle / 2f);
        float angleStep = spreadAngle / Mathf.Max(1, projectilesShotgun - 1);

        for (int i = 0; i < projectilesShotgun; i++)
        {
            float currentAngle = startAngle + (angleStep * i);
            Quaternion rotation = Quaternion.Euler(0, 0, currentAngle);
            Instantiate(bulletPrefab, firePoint.position, rotation);
        }
    }

    private IEnumerator ThrowSpawnersRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnerCooldown);

            // NOWE: Przed rzutem czyścimy listę ze zniszczonych spawnerów (tych, które gracz już zepsuł)
            activeSpawners.RemoveAll(spawner => spawner == null);

            // NOWE: Boss rzuca nowym spawnerem TYLKO, jeśli nie przekroczyliśmy ustalonego limitu
            if (spawnerPrefab != null && activeSpawners.Count < maxActiveSpawners)
            {
                GameObject thrownSpawner = Instantiate(spawnerPrefab, firePoint.position, Quaternion.identity);

                // Dodajemy wyrzucony spawner do pamięci Bossa
                activeSpawners.Add(thrownSpawner);

                Rigidbody2D spawnerRb = thrownSpawner.GetComponent<Rigidbody2D>();
                if (spawnerRb != null)
                {
                    Vector2 randomDirection = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
                    spawnerRb.linearVelocity = randomDirection * throwSpeed;
                }
            }
        }
    }
}