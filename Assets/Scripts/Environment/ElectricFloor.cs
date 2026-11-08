using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ElectricFloor : MonoBehaviour
{
    public float noneShockTime = 3f;
    public float warningTime = 1f;
    public float shockTime = 2f;

    public float damageFloor = 1f;
    public float damageStepsShock = 0.5f;
    public Sprite noneShockSprite;
    public Sprite warningSprite;
    public Sprite[] shockSprites;
    public float shockFrameTime = 0.1f;

    private readonly Dictionary<Collider2D, float> nextTimeToDamage = new Dictionary<Collider2D, float>();
    private SpriteRenderer spriteRenderer;
    private bool isShock;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = Color.white;
        StartCoroutine(Loop());
    }

    private IEnumerator Loop()
    {
        while(true)
        {
            isShock=false;
            spriteRenderer.sprite = noneShockSprite;
            yield return new WaitForSeconds(noneShockTime);
            spriteRenderer.sprite = warningSprite;
            yield return new WaitForSeconds(warningTime);
            isShock=true;
            float shockEnd = Time.time + shockTime;
            int frame =0;
            while(Time.time<shockEnd)
            {
                spriteRenderer.sprite = shockSprites[frame%shockSprites.Length];
                frame++;
                yield return new WaitForSeconds(shockFrameTime);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collider)
    {
        if(isShock)
        {
            nextTimeToDamage.TryGetValue(collider, out float next);
            if(Time.time < next)
            {
                return;
            }

            nextTimeToDamage[collider] = Time.time + damageStepsShock;
            if(collider.CompareTag("Enemy") && collider.TryGetComponent(out EnemyHealth enemy))
            {
                enemy.TakeDamage(damageFloor);
            }
            else if(collider.CompareTag("Player") && collider.TryGetComponent(out PlayerHealth player))
            {
                player.TakeDamage(damageFloor);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        nextTimeToDamage.Remove(collider);
    }
}