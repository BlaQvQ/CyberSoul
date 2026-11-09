using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public Transform firePoint;
    public float fireRate = 0.2f;
    public float bulletForce = 20f;
    public GameObject bulletPrefab;

    private float nextTimeToShoot = 0f;

    private void Update()
    {
        if (Time.timeScale == 0f || PauseMenu.isPaused || InventoryUIManager.isInventoryOpen)
        {
            return;
        }

        if(Mouse.current.leftButton.isPressed && Time.time >= nextTimeToShoot)
        {
            Shoot();
            nextTimeToShoot = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody2D rgBody = bullet.GetComponent<Rigidbody2D>();
        if (rgBody != null)
        {
            rgBody.AddForce(firePoint.right * bulletForce, ForceMode2D.Impulse);
        }
    }
}