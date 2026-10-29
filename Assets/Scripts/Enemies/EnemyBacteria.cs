using UnityEngine;

public class EnemyBacteria : MonoBehaviour
{
    [Header("Ustawienia ruchu Bakterii")]
    public float movementSpeed = 4f;
    public float stoppingDistance = 6f;
    public float retreatDistance = 4f;

    [Header("Ustawienia ataku Bakterii")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;

    private Transform playerTransform;
    private float nextTimeToShoot;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform=playerObj.transform;
        }
    }

    private void Update()
    {
        if (playerTransform == null)
        {
            return;
        }

        Vector2 toPlayer=playerTransform.position - transform.position;
        transform.rotation=Quaternion.Euler(0, 0, Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg);
        float distance=toPlayer.magnitude;
        if(distance > stoppingDistance)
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
        Vector2 bacteriumAim=playerTransform.position - firePoint.position;
        Quaternion rotation = Quaternion.Euler(0,0, Mathf.Atan2(bacteriumAim.y, bacteriumAim.x) * Mathf.Rad2Deg);
        Instantiate(bulletPrefab, firePoint.position, rotation);
    }
}