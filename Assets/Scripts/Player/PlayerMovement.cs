using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rgBody;
    private Vector2 moveInput;

    [Header("Animacja ruchu")]
    public Animator animator;

    private void Start()
    {
        rgBody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if(PauseMenu.isPaused || InventoryUIManager.isInventoryOpen)
        {
            moveInput = Vector2.zero;
            if(animator != null)
            {
                animator.SetFloat("Speed", 0f);
            }
            return;
        }

        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        if(animator != null)
        {
            animator.SetFloat("Speed", moveInput.sqrMagnitude);
            if(moveInput.sqrMagnitude > 0)
            {
                animator.SetFloat("DirectionX", moveInput.x);
                animator.SetFloat("DirectionY", moveInput.y);
            }
        }
    }

    private void FixedUpdate()
    {
        rgBody.linearVelocity = moveInput * moveSpeed;
    }

}