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
    public float avoidanceRadius = 2.5f;
    public float avoidanceStrength = 3f;
    public LayerMask spawnerLayer;

    private Transform plr;
    private Rigidbody2D body;
    private bool dashing = false;
    private bool dashReady = true;

    private Vector2 targetVel;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;

        GameObject pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null)
        {
            plr = pObj.transform;
        }
    }

    void Update()
    {
        if (plr == null || dashing) return;

        float dist = Vector2.Distance(transform.position, plr.position);
        Vector2 dirAway = (transform.position - plr.position).normalized;

        // Odskok, gdy gracz podejdzie za blisko
        if (dist < dashTriggerDistance && dashReady)
        {
            StartCoroutine(DoDash(dirAway));
            return;
        }

        // Obliczanie bazowego wektora ruchu
        Vector2 moveVel = Vector2.zero;

        if (dist < retreatDistance)
        {
            moveVel = dirAway * moveSpeed;
        }
        else if (dist > stoppingDistance)
        {
            moveVel = -dirAway * moveSpeed;
        }

        // Omijanie spawnerów na mapie
        Vector2 pushVel = Vector2.zero;
        Collider2D[] foundSpawners = Physics2D.OverlapCircleAll(transform.position, avoidanceRadius, spawnerLayer);

        foreach (Collider2D col in foundSpawners)
        {
            Vector2 awayVec = (Vector2)transform.position - (Vector2)col.transform.position;
            float spawnerDist = awayVec.magnitude;

            if (spawnerDist > 0f)
            {
                pushVel += (awayVec.normalized / spawnerDist);
            }
        }

        if (pushVel != Vector2.zero)
        {
            pushVel = pushVel.normalized * avoidanceStrength;
        }

        targetVel = moveVel + pushVel;

        // Limit maksymalnej prędkości
        if (targetVel.magnitude > moveSpeed)
        {
            targetVel = targetVel.normalized * moveSpeed;
        }
    }

    void FixedUpdate()
    {
        if (dashing) return;

        body.linearVelocity = targetVel;
    }

    private IEnumerator DoDash(Vector2 dashDir)
    {
        dashing = true;
        dashReady = false;

        body.linearVelocity = dashDir * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        body.linearVelocity = Vector2.zero;
        dashing = false;

        yield return new WaitForSeconds(dashCooldown);
        dashReady = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, avoidanceRadius);
    }
}