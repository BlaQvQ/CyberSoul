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
    public float spawnerAvoidBossRadius = 2.5f;

    private readonly List<GameObject> activeBossSpawners = new List<GameObject>();
    private Transform playerTransform;
    private Collider2D playerCollider;
    private bool isAttacking;

    private void OnEnable()
    {
        isAttacking=false;

        GameObject playerObj=GameObject.FindGameObjectWithTag("Player");
        if(playerObj!=null)
        {
            playerTransform=playerObj.transform;
            playerCollider=playerObj.GetComponent<Collider2D>();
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
        Vector2 playerTarget =playerTransform.position;
        if(playerCollider!=null)
        {
            playerTarget = playerCollider.bounds.center;
        }
        Vector2 shootToPlayer = playerTarget-(Vector2)firePoint.position;
        float baseAngle = Mathf.Atan2(shootToPlayer.y, shootToPlayer.x) * Mathf.Rad2Deg;
        float startAngle = baseAngle-shotgunShootAngle/2f;
        float angleSteps=shotgunShootAngle/Mathf.Max(1, bulletsShotgun - 1);
        for(int i=0; i<bulletsShotgun; i++)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0,0,startAngle+angleSteps*i));
        }
    }
    private static bool WallBetweenToSpawner(Vector2 from, Vector2 to)
    {
        foreach(RaycastHit2D hit in Physics2D.LinecastAll(from,to))
        {
            if(!hit.collider.isTrigger && (hit.rigidbody==null || hit.rigidbody.bodyType==RigidbodyType2D.Static))
            {
                return true;
            }
        }
        return false;
    }
    private IEnumerator ThrowBossSpawners()
    {
        while(true)
        {
            yield return new WaitForSeconds(bossSpawnerCooldown);
            activeBossSpawners.RemoveAll(spawner => spawner == null);
            if(spawnerPrefab != null && activeBossSpawners.Count<maxActiveBossSpawners)
            {
                Vector2 origin = firePoint.position;
                for(int i=0;i<8;i++)
                {
                    float angle=Random.Range(0f,360f)*Mathf.Deg2Rad;
                    Vector2 direction =new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
                    Vector2 destination = origin + direction * (spawnerAvoidBossRadius + 1f);
                    if (WallBetweenToSpawner(origin,destination))
                    {
                        continue;
                    }
                    GameObject bossSpawner = Instantiate(spawnerPrefab, origin + direction * spawnerAvoidBossRadius, Quaternion.identity);
                    activeBossSpawners.Add(bossSpawner);
                    if (bossSpawner.TryGetComponent(out Rigidbody2D bossSpawnerBody))
                    {
                        bossSpawnerBody.linearVelocity = direction * throwSpeedBossSpawner;
                    }
                    break;
                }
            }
        }
    }
}