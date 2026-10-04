using System.Collections;
using UnityEngine;

public class BossCombat : MonoBehaviour
{
    [Header("Główne Ustawienia")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public float attackCooldown = 3f;

    [Header("Atak 360 Stopni")]
    public int projectiles360 = 12;

    [Header("Atak Wachlarzem (Shotgun)")]
    // Liczba pocisków w jednej fali.
    public int projectilesShotgun = 5;
    // Całkowity kąt, na jakim rozproszą się pociski (60 to klasyczny stożek).
    public float spreadAngle = 60f;

    private Transform player;
    private bool isAttacking = false;

    void Start()
    {
        // Szukamy gracza, aby Boss wiedział, w którą stronę wycelować "Shotguna"
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        // Jeśli nie ma gracza lub Boss już wykonuje atak, czekamy.
        if (player == null || isAttacking) return;

        StartCoroutine(PerformRandomAttack());
    }

    private IEnumerator PerformRandomAttack()
    {
        isAttacking = true;

        // Losujemy liczbę całkowitą z przedziału: od 0 włącznie do 2 wyłącznie (czyli 0 lub 1).
        int attackType = Random.Range(0, 2);

        if (attackType == 0)
        {
            Fire360();
        }
        else
        {
            FireShotgun();
        }

        // Czekamy ustalony czas przed kolejnym rzutem kostką i atakiem.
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
        // 1. Obliczamy wektor kierunku do gracza.
        Vector2 directionToPlayer = player.position - firePoint.position;

        // 2. Przeliczamy ten kierunek na bazowy kąt w stopniach (celownik na środku gracza).
        float baseAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;

        // 3. Obliczamy kąt startowy, cofając się o połowę rozrzutu (skrajny lewy pocisk).
        float startAngle = baseAngle - (spreadAngle / 2f);

        // 4. Obliczamy odstęp między poszczególnymi pociskami.
        // Dzielimy przez (ilość - 1), by pierwszy i ostatni pocisk stanowiły idealne granice stożka.
        float angleStep = spreadAngle / Mathf.Max(1, projectilesShotgun - 1);

        for (int i = 0; i < projectilesShotgun; i++)
        {
            // Wyliczamy kąt dla obecnego pocisku w pętli.
            float currentAngle = startAngle + (angleStep * i);
            Quaternion rotation = Quaternion.Euler(0, 0, currentAngle);

            // Klonujemy pocisk i nadajemy mu odpowiedni obrót.
            Instantiate(bulletPrefab, firePoint.position, rotation);
        }
    }
}