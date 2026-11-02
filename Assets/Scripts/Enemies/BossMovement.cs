using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class BossMovement : MonoBehaviour 
{
    [Header("Ruchy Bossa")]
    public float movementSpeed = 4f;
    public float backMovementSpeed = 5f;
    public float stoppingDistance = 8f;
    public float retreatDistance = 5f;

    [Header("Ruchy odskoków Bossa")]
    public float dashSpeed = 10f;
    public float dashDuration = 0.2f;
    public float dashTriggerDistance = 2.5f;
    public float dashCooldown = 2f;

    [Header("Omijanie spawnerów przez Bossa, które sam wyrzuca")]
    public float avoidRadius = 2.5f;
    public float avoidForce = 3f;
    public LayerMask spawnerLayer;
    private static readonly float[] AngleDash = { 0f, 45f,-45f, 90f,-90f};
    public Animator animator;
    private Transform playerTransform;
    private Rigidbody2D rgBody;
    private bool isDashing;
    private bool canDash = true;
    private Vector2 targetVelocity;
    private Vector2 dashVelocity;
    private ContactFilter2D dashFilter;
    private readonly RaycastHit2D[] dashHits = new RaycastHit2D[8];

    private void Start()
    {
        rgBody = GetComponent<Rigidbody2D>();
        rgBody.gravityScale = 0f;
        rgBody.freezeRotation = true;
        dashFilter.useTriggers = false;
        dashFilter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if(playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    private void Update()
    {
        if(playerTransform == null)
        {
            return;
        }
        if(animator!=null)
        {
            Vector2 direction=(playerTransform.position - transform.position).normalized;
            animator.SetFloat("DirectionX", direction.x);
            animator.SetFloat("DirectionY", direction.y);
        }
        if(isDashing)
        {
            return;
        }
        float distanceToPlayer= Vector2.Distance(transform.position, playerTransform.position);
        Vector2 awayFromPlayer =(transform.position - playerTransform.position).normalized;
        if (distanceToPlayer < dashTriggerDistance && canDash)
        {
            StartCoroutine(Dash(DashDirection(awayFromPlayer)));
            return;
        }

        Vector2 moveVelocity = Vector2.zero;
        if (distanceToPlayer < retreatDistance)
        {
            moveVelocity = awayFromPlayer * backMovementSpeed;

        }
        else if (distanceToPlayer > stoppingDistance)
        {
            moveVelocity = -awayFromPlayer * movementSpeed;
        }
        targetVelocity=Vector2.ClampMagnitude(moveVelocity + AvoidSpawner(), movementSpeed);

    }

    private IEnumerator Dash(Vector2 direction)
    {
        isDashing=true;
        canDash = false;
        dashVelocity = direction * dashSpeed;
        yield return new WaitForSeconds(dashDuration);

        rgBody.linearVelocity=Vector2.zero;
        isDashing=false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private Vector2 DashDirection(Vector2 awayDirection)
    {
        float dashDistance =dashSpeed * dashDuration;
        Vector2 bestPossibleDirection=awayDirection;
        float bestDistance = -1f;
        foreach(float angle in AngleDash)
        {
            Vector2 direction = Quaternion.Euler(0, 0, angle) * awayDirection;
            float distance = dashDistance;
            int dashCount = rgBody.Cast(direction, dashFilter, dashHits, dashDistance);
            for(int i = 0; i < dashCount; i++)
            {
                distance = Mathf.Min(distance, dashHits[i].distance);
            }
            if(distance > bestDistance + 0.1f)
            {
                bestDistance = distance;
                bestPossibleDirection = direction;
            }
        }
        return bestPossibleDirection;
    }

    private Vector2 AvoidSpawner()
    {
        Vector2 pushSpewner = Vector2.zero;
        Collider2D[] foundSpawners = Physics2D.OverlapCircleAll(transform.position, avoidRadius, spawnerLayer);
        foreach (Collider2D spawner in foundSpawners)
        {
            Vector2 away = (Vector2)transform.position - (Vector2)spawner.transform.position;
            float spawnerDistance = away.magnitude;
            if(spawnerDistance > 0f)
            {
                pushSpewner += (away.normalized / spawnerDistance);
            }
        }

        return pushSpewner.normalized * avoidForce;
    }

    private void FixedUpdate()
    {
        if(isDashing)
        {
            rgBody.linearVelocity = dashVelocity;
        }
        else
        {
            rgBody.linearVelocity = targetVelocity;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, avoidRadius);
    }
}