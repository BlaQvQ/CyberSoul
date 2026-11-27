using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float movementSpeed = 5f;

    private Rigidbody2D rgBody;
    private Vector2 moveInput;

    [Header("Animacja ruchu")]
    public Animator animator;

    private InputAction moveAction;

    private void Start()
    {
        rgBody = GetComponent<Rigidbody2D>();
        moveAction=InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        if(Time.timeScale==0f || PauseMenu.isPaused || InventoryUIManager.isInventoryOpen)
        {
            moveInput = Vector2.zero;
            if(animator != null)
            {
                animator.SetFloat("Speed", 0f);
            }
            return;
        }

        moveInput =moveAction.ReadValue<Vector2>().normalized;
        if(animator != null)
        {
            animator.SetFloat("Speed", moveInput.sqrMagnitude);
            if(moveInput.sqrMagnitude> 0)
            {
                animator.SetFloat("DirectionX", moveInput.x);
                animator.SetFloat("DirectionY", moveInput.y);
            }
        }
    }

    private void FixedUpdate()
    {
        rgBody.linearVelocity = moveInput * movementSpeed;
    }

}