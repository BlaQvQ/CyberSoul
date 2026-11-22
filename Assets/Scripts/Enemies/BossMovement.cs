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
    public float stuckTime=0.4f;
    public float stuckMovementSpeed =2f;
    public float sightRadius = 0.3f;
    public float firingSpotTime=3f;
    public float wallLookAhead=2.5f;
    public float turnSmoothing=8f;
    private static readonly float[] AngleDash= {0f, 45f, -45f, 90f, -90f};
    private static readonly float[] AngleSteer= { 22.5f,45f,67.5f,90f};
    public Animator animator;
    private Transform playerTransform;
    private Rigidbody2D rgBody;
    private bool isDashing;
    private bool canDash = true;
    private Vector2 targetVelocity;
    private Vector2 dashVelocity;
    private ContactFilter2D dashFilter;
    private readonly RaycastHit2D[] dashHits = new RaycastHit2D[8];
    private float stuckTimer = 0f;
    private Vector2 lastPosition;
    private bool hasLineOfSight =true;
    private Collider2D playerCollider;
    private float bossRadius;
    private float firingSpotTimer;
    private float playerReach;
    private float steerSide=1f;
    private Vector2 firingSpot;

    private void Start()
    {
        rgBody = GetComponent<Rigidbody2D>();
        rgBody.gravityScale = 0f;
        rgBody.freezeRotation = true;
        lastPosition=rgBody.position;
        bossRadius = GetComponent<CircleCollider2D>().radius*transform.lossyScale.x;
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
            playerCollider = playerObj.GetComponent<Collider2D>();
            if(playerCollider != null)
            {
                playerReach =Mathf.Min(playerCollider.bounds.extents.x, playerCollider.bounds.extents.y);
            }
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
        Vector2 playerTarget = PlayerTarget();
        Vector2 toPlayerTarget = playerTarget - (Vector2)transform.position;
        hasLineOfSight = !WallBetweenToPlayer(transform.position, toPlayerTarget.normalized,toPlayerTarget.magnitude-playerReach);
        Color sightColor = Color.red;
        if (hasLineOfSight)
        {
            sightColor = Color.green;
        }
        Debug.DrawLine(transform.position, playerTarget, sightColor);
        if (distanceToPlayer < dashTriggerDistance && canDash)
        {
            StartCoroutine(Dash(DashDirection(awayFromPlayer)));
            return;
        }

        Vector2 moveVelocity = Vector2.zero;
        if (!hasLineOfSight)
        {
            if(firingSpotTimer<=0f)
            {
                firingSpot = FiringSpot(playerTarget);
            }
            firingSpotTimer = firingSpotTime;
        }
        else if(distanceToPlayer>=retreatDistance)
        {
            firingSpotTimer = 0f;
        }
        if(firingSpotTimer >0f)
        {
            firingSpotTimer-=Time.deltaTime;
            Vector2 firingSpot=FiringSpot(playerTarget);
            Debug.DrawLine(rgBody.position, firingSpot, Color.yellow);
            Vector2 toFiringSpot = firingSpot - rgBody.position;
            if (toFiringSpot.magnitude < 0.5f)
            {
                firingSpotTimer =0f;
            }
            else
            {
                moveVelocity= toFiringSpot.normalized * movementSpeed;
            }
        }
        else if (distanceToPlayer <retreatDistance)
        {
            moveVelocity = awayFromPlayer * backMovementSpeed;
        }
        else if (distanceToPlayer >stoppingDistance)
        {
            moveVelocity =-awayFromPlayer * movementSpeed;
        }
        Vector2 steeredVelocity = SteerAroundWalls(Vector2.ClampMagnitude(moveVelocity+AvoidSpawner(),movementSpeed));
        targetVelocity =Vector2.Lerp(targetVelocity, steeredVelocity, turnSmoothing * Time.deltaTime);

    }

    private bool DirectionFree(Vector2 direction)
    {
        int hitCount = rgBody.Cast(direction, dashFilter, dashHits, wallLookAhead);
        for (int i = 0; i < hitCount; i++)
        {
            if (IsWall(dashHits[i].collider) && Vector2.Dot(dashHits[i].normal, direction) < -0.1f)
            {
                return false;
            }
        }
        return true;
    }
    private Vector2 SteerAroundWalls(Vector2 velocity)
    {
        if(velocity.sqrMagnitude<0.01f)
        {
            return velocity;
        }
        Vector2 direction = velocity.normalized;
        if(DirectionFree(direction))
        {
            return velocity;
        }
        foreach (float angle in AngleSteer)
        {
            Vector2 turned =Quaternion.Euler(0, 0, angle * steerSide) * direction;
            if(DirectionFree(turned))
            {
                return turned * velocity.magnitude;
            }
            turned = Quaternion.Euler(0, 0, -angle * steerSide) * direction;
            if(DirectionFree(turned))
            {
                steerSide=-steerSide;
                return turned * velocity.magnitude;
            }
        }
        return velocity;
    }

    private bool WallBetweenToPlayer(Vector2 from, Vector2 direction, float distance)
    {
        foreach(RaycastHit2D hit in Physics2D.CircleCastAll(from, sightRadius, direction, distance))
        {
            if(IsWall(hit.collider))
            {
                return true;
            }
        }
        return false;
    }

    private Vector2 PlayerTarget()
    {
        if (playerCollider != null)
        {
            return playerCollider.bounds.center;
        }
        return playerTransform.position;
    }

    private Vector2 FiringSpot(Vector2 playerTarget)
    {
        float spotDistance =(retreatDistance + stoppingDistance) / 2f;
        Vector2 bestSpot =rgBody.position;
        float bestDistance =float.MaxValue;
        for(int i=0;i<8;i++)
        {
            Vector2 direction=Quaternion.Euler(0, 0, i * 45f) * Vector2.right;
            Vector2 spot =playerTarget+direction * spotDistance;
            float distance = Vector2.Distance(rgBody.position, spot);
            if(distance < bestDistance && !WallBetweenToPlayer(playerTarget + direction * playerReach, direction, spotDistance-playerReach) && !WallNear(spot, bossRadius))
            {
                bestDistance = distance;
                bestSpot = spot;
            }
        }
        return bestSpot;
    }

    private static bool IsWall(Collider2D collider)
    {
        if(collider.isTrigger)
        {
            return false;
        }
        if(collider.attachedRigidbody==null)
        {
            return true;
        }
        return collider.attachedRigidbody.bodyType == RigidbodyType2D.Static;
    }

    private bool WallNear(Vector2 point, float radius)
    {
        foreach (Collider2D collider in Physics2D.OverlapCircleAll(point, radius))
        {
            if (IsWall(collider))
            {
                return true;
            }
        }
        return false;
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

    private void CheckStuck()
    {
        float actualMovement =(rgBody.position - lastPosition).magnitude/Time.fixedDeltaTime;
        bool wantsToMove = targetVelocity.magnitude > stuckMovementSpeed;
        if((wantsToMove || !hasLineOfSight) && actualMovement <stuckMovementSpeed)
        {
            stuckTimer += Time.fixedDeltaTime;
        }
        else
        {
            stuckTimer = 0f;
        }

        if(stuckTimer >= stuckTime && !isDashing)
        {
            stuckTimer=0f;
            Vector2 dashBase=targetVelocity.normalized;
            if(!hasLineOfSight)
            {
                Vector2 toPlayer=(Vector2)(playerTransform.position - transform.position);
                dashBase=Vector2.Perpendicular(toPlayer.normalized);
            }
            StartCoroutine(Dash(DashDirection(dashBase)));
        }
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
            CheckStuck();
        }
        lastPosition = rgBody.position;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, avoidRadius);
    }
}