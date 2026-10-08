using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossMovement : MonoBehaviour
{
    [Header("Parametry Zwykłego Ruchu (Jak u Bakterii)")]
    public float moveSpeed = 4f;
    public float stoppingDistance = 8f;
    public float retreatDistance = 5f;

    [Header("Parametry Awaryjnego Odskoku (Dash)")]
    public float dashTriggerDistance = 2.5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 2f;

    [Header("Pole Odpychające (Omijanie Spawnerów)")]
    // Promień, w jakim Boss wyczuwa spawery (powinien być nieco większy niż jego kolider)
    public float avoidanceRadius = 2.5f;
    // Z jaką siłą Boss jest odpychany od spawnera. Im większa wartość, tym szerszym łukiem go omija.
    public float avoidanceStrength = 3f;
    // Warstwa (Layer), na której znajdują się spawenery
    public LayerMask spawnerLayer;

    private Transform player;
    private Rigidbody2D rb;
    private bool isDashing = false;
    private bool canDash = true;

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
        if (player == null || isDashing) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        Vector2 directionAway = (transform.position - player.position).normalized;

        if (distanceToPlayer < dashTriggerDistance && canDash)
        {
            StartCoroutine(PerformDash(directionAway));
            return;
        }

        // --- GŁÓWNY WEKTOR RUCHU ---
        Vector2 baseVelocity = Vector2.zero;

        if (distanceToPlayer < retreatDistance)
        {
            baseVelocity = directionAway * moveSpeed;
        }
        else if (distanceToPlayer > stoppingDistance)
        {
            baseVelocity = -directionAway * moveSpeed;
        }

        // --- SYSTEM OMIJANIA SPAWNERÓW (WEKTOR ODPYCHAJĄCY) ---
        Vector2 avoidanceVelocity = Vector2.zero;

        // Szukamy wszystkich obiektów na warstwie spawnerów, które znalazły się w promieniu radaru
        Collider2D[] nearbySpawners = Physics2D.OverlapCircleAll(transform.position, avoidanceRadius, spawnerLayer);

        foreach (Collider2D spawner in nearbySpawners)
        {
            // Obliczamy wektor wskazujący od spawnera do Bossa (kierunek ucieczki od przeszkody)
            Vector2 pushDirection = (Vector2)transform.position - (Vector2)spawner.transform.position;
            float distanceToSpawner = pushDirection.magnitude;

            // Zabezpieczenie przed błędem dzielenia przez zero
            if (distanceToSpawner > 0f)
            {
                // Im bliżej spawnera jest Boss, tym silniejszy staje się wektor odpychający
                avoidanceVelocity += (pushDirection.normalized / distanceToSpawner);
            }
        }

        // Jeśli jakikolwiek spawner jest w pobliżu, normalizujemy sumę wektorów odpychających i nakładamy siłę
        if (avoidanceVelocity != Vector2.zero)
        {
            avoidanceVelocity = avoidanceVelocity.normalized * avoidanceStrength;
        }

        // Łączymy bazowy ruch Bossa (w stronę gracza / od gracza) z systemem omijania
        desiredVelocity = baseVelocity + avoidanceVelocity;

        // Ograniczamy ostateczną prędkość do moveSpeed, aby Boss nie zaczął latać z prędkością światła 
        // po zsumowaniu wektorów ruchu i odpychania.
        if (desiredVelocity.magnitude > moveSpeed)
        {
            desiredVelocity = desiredVelocity.normalized * moveSpeed;
        }
    }

    void FixedUpdate()
    {
        if (isDashing) return;

        // Unity 6 - standard linearVelocity
        rb.linearVelocity = desiredVelocity;
    }

    private IEnumerator PerformDash(Vector2 dashDirection)
    {
        isDashing = true;
        canDash = false;

        rb.linearVelocity = dashDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        rb.linearVelocity = Vector2.zero;
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    // Pomocnicza funkcja rysująca w edytorze promień radaru, ułatwia ustawienie avoidanceRadius
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, avoidanceRadius);
    }
}