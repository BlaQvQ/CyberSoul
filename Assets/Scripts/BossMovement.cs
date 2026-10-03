using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossMovement : MonoBehaviour
{
    [Header("Parametry Zwykłego Ruchu (Jak u Bakterii)")]
    public float moveSpeed = 4f;
    public float stoppingDistance = 8f;  // Jeśli Haker jest dalej, Boss idzie do niego
    public float retreatDistance = 5f;   // Jeśli Haker jest bliżej, Boss powoli się cofa

    [Header("Parametry Awaryjnego Odskoku (Dash)")]
    public float dashTriggerDistance = 2.5f; // Zasięg krytyczny - wywołuje nagły odskok!
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 2f;

    private Transform player;
    private Rigidbody2D rb;
    private bool isDashing = false;
    private bool canDash = true;

    // Zmienna przechowująca wektor kierunku, który aplikujemy w FixedUpdate
    private Vector2 desiredVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        // Jeśli nie ma gracza lub Boss wykonuje odskok, omijamy obliczenia
        if (player == null || isDashing) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Obliczamy wektor wskazujący kierunek OD gracza (do ucieczki)
        Vector2 directionAway = (transform.position - player.position).normalized;

        // 1. Zabezpieczenie awaryjne (DASH) - sprawdza się w pierwszej kolejności
        if (distanceToPlayer < dashTriggerDistance && canDash)
        {
            StartCoroutine(PerformDash(directionAway));
            return;
        }

        // 2. Logika ciągłego ruchu oparta na strefach (jak u Bakterii)
        if (distanceToPlayer < retreatDistance)
        {
            // Haker blisko: ciągłe wycofywanie się
            desiredVelocity = directionAway * moveSpeed;
        }
        else if (distanceToPlayer > stoppingDistance)
        {
            // Haker za daleko: podchodzenie (odwracamy wektor "directionAway" minusem)
            desiredVelocity = -directionAway * moveSpeed;
        }
        else
        {
            // Haker w zasięgu optymalnym (pomiędzy retreat a stopping): Boss stoi
            desiredVelocity = Vector2.zero;
        }
    }

    // W Unity 6 wprowadzamy prędkość wyłącznie tutaj
    void FixedUpdate()
    {
        if (isDashing) return; // Jeśli trwa Dash, nie nadpisuj prędkości

        rb.linearVelocity = desiredVelocity;
    }

    private IEnumerator PerformDash(Vector2 dashDirection)
    {
        isDashing = true;
        canDash = false;

        // Włączamy ogromną prędkość dasha
        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        // Zatrzymujemy Bossa po ułamku sekundy
        rb.linearVelocity = Vector2.zero;
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}