using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public float movementSpeed = 2f;
    private Transform playerTransform;
    public Animator animator;

    private void Start()
    {
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if(playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    private void Update()
    {
        if(playerTransform != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, movementSpeed * Time.deltaTime);
            if (animator != null)
            {
                Vector2 direction = (playerTransform.position - transform.position).normalized;
                animator.SetFloat("DirectionX", direction.x);
                animator.SetFloat("DirectionY", direction.y);
            }
        }
    }
}