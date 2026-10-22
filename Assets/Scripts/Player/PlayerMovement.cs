using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D body;
    private Vector2 moveInput;

    [Header("Animacja")]
    public Animator animator;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (PauseMenu.isPaused || InventoryUIManager.isInventoryOpen)
        {
            moveInput = Vector2.zero;

            if (animator != null) animator.SetFloat("Predkosc", 0f);
            return;
        }

        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput = moveInput.normalized;

        if (animator != null)
        {
            animator.SetFloat("Predkosc", moveInput.sqrMagnitude);

            if (moveInput.sqrMagnitude > 0)
            {
                animator.SetFloat("KierunekX", moveInput.x);
                animator.SetFloat("KierunekY", moveInput.y);
            }
        }
    }

    private void FixedUpdate()
    {
        body.linearVelocity = moveInput * speed;
    }
}