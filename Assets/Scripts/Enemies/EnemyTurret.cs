using UnityEngine;

public class EnemyTurret : MonoBehaviour
{
    [Header("Ustawienia Ataku")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Transform turretHead;
    public float fireRate = 1.5f;
    public float attackRange = 10f;

    private float shotTimer = 0f;
    private Transform plr;

    void Start()
    {
        GameObject pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null)
        {
            plr = pObj.transform;
        }
    }

    void Update()
    {
        if (plr == null) return;

        float dist = Vector2.Distance(transform.position, plr.position);

        if (dist <= attackRange)
        {
            // Obracamy samą głowicę wieżyczki w stronę gracza
            Vector2 dir = plr.position - turretHead.position;
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            turretHead.rotation = Quaternion.Euler(0, 0, ang);

            if (Time.time >= shotTimer)
            {
                Fire();
                shotTimer = Time.time + fireRate;
            }
        }
    }

    void Fire()
    {
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}