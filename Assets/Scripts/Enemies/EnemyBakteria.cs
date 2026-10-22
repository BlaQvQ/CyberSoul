using UnityEngine;

public class EnemyBakteria : MonoBehaviour
{
    [Header("Ustawienia Ruchu")]
    public float speed = 1.5f;
    public float stoppingDistance = 6f;
    public float retreatDistance = 4f;

    [Header("Ustawienia Ataku")]
    public float fireRate = 2f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    private float nextShotTimer;
    private Transform plr;

    private void Start()
    {
        GameObject pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj != null)
        {
            plr = pObj.transform;
        }
    }

    private void Update()
    {
        if (plr == null) return;

        // Obrót w stronę gracza
        Vector2 lookDir = plr.position - transform.position;
        float ang = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, ang);

        float dist = Vector2.Distance(transform.position, plr.position);

        // Utrzymywanie dystansu
        if (dist > stoppingDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, plr.position, speed * Time.deltaTime);
        }
        else if (dist < retreatDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, plr.position, -speed * Time.deltaTime);
        }

        // Strzelanie po odczekaniu czasu fireRate
        if (Time.time >= nextShotTimer && dist <= stoppingDistance)
        {
            FireBullet();
            nextShotTimer = Time.time + fireRate;
        }

        void FireBullet()
        {
            Vector2 shotDir = plr.position - firePoint.position;
            float shotAng = Mathf.Atan2(shotDir.y, shotDir.x) * Mathf.Rad2Deg;
            Quaternion rot = Quaternion.Euler(0, 0, shotAng);

            Instantiate(bulletPrefab, firePoint.position, rot);
        }
    }
}