using UnityEngine;

public class EnemyTurret : MonoBehaviour
{
    [Header("Ustawienia ataku wieżyczki")]
    public Transform firePoint;
    public Transform turretHeadGun;
    public GameObject bulletPrefab;
    public float attackRange = 10f;
    public float fireRate = 1.5f;

    private Transform player;
    private float nextTimeToShoot;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if(playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void Update()
    {
        if(player == null || Vector2.Distance(transform.position, player.position) > attackRange)
        {
            return;
        }

         Vector2 toPlayer = player.position - turretHeadGun.position;
         turretHeadGun.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg);
         if (Time.time >= nextTimeToShoot)
         {
             Instantiate(bulletPrefab, firePoint.position, turretHeadGun.rotation);
             nextTimeToShoot = Time.time + fireRate;
         }

    }
}