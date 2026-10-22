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
    public float spawnerCooldown = 10f;
    public float throwSpeed = 12f;

    public int maxActiveSpawners = 2;
    private List<GameObject> spawnedList = new List<GameObject>();

    private Transform plr;
    private bool atkActive = false;

    void OnEnable()
    {
        atkActive = false;

        GameObject pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null)
        {
            plr = pObj.transform;
        }

        StartCoroutine(SpawnerThrowLoop());
    }

    void Update()
    {
        if (plr == null || atkActive) return;

        StartCoroutine(DoRandomAtk());
    }

    private IEnumerator DoRandomAtk()
    {
        atkActive = true;

        // Losujemy jeden z dwóch ataków (0 lub 1)
        int rndAtk = Random.Range(0, 2);

        if (rndAtk == 0)
        {
            ShootCircle();
        }
        else
        {
            ShootSpread();
        }

        yield return new WaitForSeconds(attackCooldown);
        atkActive = false;
    }

    private void ShootCircle()
    {
        // Wyliczamy odstęp kątowy między pociskami
        float step = 360f / projectiles360;
        float ang = 0f;

        for (int i = 0; i < projectiles360; i++)
        {
            Quaternion rot = Quaternion.Euler(0, 0, ang);
            Instantiate(bulletPrefab, firePoint.position, rot);
            ang += step;
        }
    }

    private void ShootSpread()
    {
        // Kierunek i kąt bazowy w stronę gracza
        Vector2 dirToPlr = plr.position - firePoint.position;
        float mainAng = Mathf.Atan2(dirToPlr.y, dirToPlr.x) * Mathf.Rad2Deg;
        float startAng = mainAng - (spreadAngle / 2f);
        float step = spreadAngle / Mathf.Max(1, projectilesShotgun - 1);

        for (int i = 0; i < projectilesShotgun; i++)
        {
            float ang = startAng + (step * i);
            Quaternion rot = Quaternion.Euler(0, 0, ang);
            Instantiate(bulletPrefab, firePoint.position, rot);
        }
    }

    private IEnumerator SpawnerThrowLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnerCooldown);

            // Usuwamy z listy zniszczone wcześniej spawnery
            spawnedList.RemoveAll(s => s == null);

            // Rzucamy nowy spawner tylko poniżej limitu
            if (spawnerPrefab != null && spawnedList.Count < maxActiveSpawners)
            {
                GameObject newSpawner = Instantiate(spawnerPrefab, firePoint.position, Quaternion.identity);
                spawnedList.Add(newSpawner);

                Rigidbody2D rb = newSpawner.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector2 rndDir = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
                    rb.linearVelocity = rndDir * throwSpeed;
                }
            }
        }
    }
}