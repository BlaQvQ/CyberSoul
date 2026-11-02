using UnityEngine;

public class EnemyBacteria : MonoBehaviour
{
    public float movementSpeed = 4f;
    public float stoppingDistance = 6f;
    public float retreatDistance = 4f;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public Animator animator;
    private Transform playerTransform;
    private float nextTimeToShoot;
    private float firePointDistance;

    private void Start()
    {
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform=playerObj.transform;
        }
        firePointDistance = Vector2.Distance(firePoint.position, transform.position);
    }

    private void Update()
    {
        if (playerTransform == null)
        {
            return;
        }

        Vector2 toPlayer=playerTransform.position - transform.position;
        Vector2 direction = toPlayer.normalized;
        float distance = toPlayer.magnitude;
        firePoint.position = (Vector2)transform.position + direction * firePointDistance;
        if(animator!=null)
        {
            animator.SetFloat("DirectionX", direction.x);
            animator.SetFloat("DirectionY", direction.y);
        }
        if (distance > stoppingDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, movementSpeed * Time.deltaTime);
        }
        else if (distance < retreatDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, -movementSpeed * Time.deltaTime);
        }

        if(Time.time >= nextTimeToShoot && distance <= stoppingDistance)
        {
            Shoot();
            nextTimeToShoot = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        Vector2 bacteriaAim=playerTransform.position - firePoint.position;
        Quaternion rotation = Quaternion.Euler(0,0, Mathf.Atan2(bacteriaAim.y, bacteriaAim.x) * Mathf.Rad2Deg);
        Instantiate(bulletPrefab, firePoint.position, rotation);
    }
}