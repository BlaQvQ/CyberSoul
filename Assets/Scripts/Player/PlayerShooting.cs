using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletForce = 20f;
    public float fireRate = 0.2f;

    private float nextShot = 0f;

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (PauseMenu.isPaused) return;
        if (InventoryUIManager.isInventoryOpen) return;

        if (Input.GetMouseButton(0))
        {
            if (Time.time >= nextShot)
            {
                FireProjectile();
                nextShot = Time.time + fireRate;
            }
        }
    }

    void FireProjectile()
    {
        GameObject proj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D body = proj.GetComponent<Rigidbody2D>();

        if (body != null)
        {
            body.AddForce(firePoint.right * bulletForce, ForceMode2D.Impulse);
        }
    }
}