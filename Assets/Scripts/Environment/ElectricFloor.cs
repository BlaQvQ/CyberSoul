using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ElectricFloor : MonoBehaviour
{
    [Header("Czasy faz rażenia w sekundach")]
    public float noneShockTime = 3f;
    public float warningTime = 1f;
    public float shockTime = 2f;

    [Header("Obrażenia podłogi")]
    public float damageFloor = 1f;
    public float damageStepsShock = 0.5f;

    private readonly Dictionary<Collider2D, float> nextTimeToDamage = new Dictionary<Collider2D, float>();
    private SpriteRenderer spriteRenderer;
    private bool isShock;
    private static readonly Color NoneShockColor = new Color(0f,0.5f,1f,0f); 
    private static readonly Color WarningColor = new Color(0f,0.5f,1f,0.3f);
    private static readonly Color ShockTimeColor = new Color(0f,1f,1f,0.8f);

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = NoneShockColor;
        StartCoroutine(Loop());
    }

    private IEnumerator Loop()
    {
        while(true)
        {
            isShock=false;
            spriteRenderer.color = NoneShockColor;
            yield return new WaitForSeconds(noneShockTime);

            spriteRenderer.color = WarningColor;
            yield return new WaitForSeconds(warningTime);

            isShock=true;
            spriteRenderer.color = ShockTimeColor;
            yield return new WaitForSeconds(shockTime);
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