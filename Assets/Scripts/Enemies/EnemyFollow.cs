using Unity.AppUI.Core;
using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public float movementSpeed = 2f;
    private Transform playerTransform;
    public Animator animator;
    public Vector2 directionVelocity;
    public float acceleration = 30f;
    public Rigidbody2D rgBody;

    private void Start()
    {
        rgBody = GetComponent<Rigidbody2D>();
        if (animator == null)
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
            if(playerTransform==null)
            {
                directionVelocity = Vector2.zero;
                return;
            }
            Vector2 toPlayer=playerTransform.position - transform.position;
            Vector2 direction =toPlayer.normalized;
            directionVelocity = direction * movementSpeed;
            if (animator != null)
            {
                animator.SetFloat("DirectionX", direction.x);
                animator.SetFloat("DirectionY", direction.y);
            }
        }
    }

    private void FixedUpdate() 
    {
        rgBody.linearVelocity =Vector2.MoveTowards(rgBody.linearVelocity, directionVelocity, acceleration * Time.fixedDeltaTime);
    }
}