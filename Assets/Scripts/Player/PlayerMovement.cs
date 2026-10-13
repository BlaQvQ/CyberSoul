using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;

    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if (PauseMenu.isPaused) return;

        //Ruch lewo-prawo
        movement.x = Input.GetAxisRaw("Horizontal");

        //Ruch góra-dół
        movement.y = Input.GetAxisRaw("Vertical");

        movement = movement.normalized;

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;
    }
}
