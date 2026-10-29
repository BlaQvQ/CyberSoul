using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BossCombat : MonoBehaviour
{
    [Header("Boss: Atak")]
    public Transform firePoint;
    public float attackBossCooldown = 3f;
    public GameObject bulletPrefab;

    [Header("Boss: Atak typu 360 stopni")]
    public int bullets360 = 12;

    [Header("Boss: Atak typu shotgun")]
    public int bulletsShotgun = 5;
    public float shotgunShootAngle = 60f;

    [Header("Boss: Atak typu wypuszczanie spawnerów")]
    public GameObject spawnerPrefab;
    public float bossSpawnerCooldown = 10f;
    public int maxActiveBossSpawners = 2;
    public float throwSpeedBossSpawner = 12f;

    private readonly List<GameObject> activeBossSpawners = new List<GameObject>();
    private Transform playerTransform;
    private bool isAttacking;

    private void OnEnable()
    {
        isAttacking=false;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if(playerObj!=null)
        {
            playerTransform = playerObj.transform;
        }

        StartCoroutine(ThrowBossSpawners());
    }

    private void Update()
    {
        if(playerTransform == null || isAttacking)
        {
            return;
        }

        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        isAttacking=true;
        if(Random.Range(0, 2)==0)
        {
            Shoot360();
        }
        else
        {
            ShootShotgun();
        }
        yield return new WaitForSeconds(attackBossCooldown);
        isAttacking = false;
    }

    private void Shoot360()
    {
        float angleSteps = 360f / bullets360;
        for (int i = 0; i < bullets360; i++)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, angleSteps * i));
        }
    }

    private void ShootShotgun()
    {
        Vector2 shootToPlayer = playerTransform.position - firePoint.position;
        float baseAngle = Mathf.Atan2(shootToPlayer.y, shootToPlayer.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle-shotgunShootAngle/2f;
        float angleSteps=shotgunShootAngle/Mathf.Max(1, bulletsShotgun - 1);
        for(int i=0; i<bulletsShotgun; i++)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0,0,startAngle+angleSteps*i));
        }
    }

    private IEnumerator ThrowBossSpawners()
    {
        while(true)
        {
            yield return new WaitForSeconds(bossSpawnerCooldown);
            activeBossSpawners.RemoveAll(spawner => spawner == null);
            if(spawnerPrefab != null && activeBossSpawners.Count<maxActiveBossSpawners)
            {
                GameObject bossSpawner = Instantiate(spawnerPrefab, firePoint.position, Quaternion.identity);
                activeBossSpawners.Add(bossSpawner);
                if(bossSpawner.TryGetComponent(out Rigidbody2D bossSpawnerBody))
                {
                    Vector2 direction = new Vector2(Random.Range(-1f,1f),Random.Range(-1f,1f)).normalized;
                    bossSpawnerBody.linearVelocity=direction*throwSpeedBossSpawner;
                }
            }
        }
    }
}