using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    [Header("Animacja")]
    public Animator animator; // <--- DODANO: Odnośnik do Animatora

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (PauseMenu.isPaused || InventoryUIManager.isInventoryOpen)
        {
            movement = Vector2.zero;

            // WYJAŚNIENIE: Zatrzymujemy animację chodzenia podczas pauzy lub w ekwipunku, ustawiając prędkość w Animatorze na 0.
            if (animator != null) animator.SetFloat("Predkosc", 0f);
            return;
        }

        // Ruch lewo-prawo
        movement.x = Input.GetAxisRaw("Horizontal");

        // Ruch góra-dół
        movement.y = Input.GetAxisRaw("Vertical");

        movement = movement.normalized;

        // WYJAŚNIENIE: Przekazujemy do Animatora informację, czy postać w ogóle się porusza. 
        // Wartość sqrMagnitude to po prostu "siła" wychylenia klawiszy (od 0 do 1). 
        // Jeśli stoimy w miejscu, wyśle 0 (co uruchomi animację Idle). Jeśli idziemy, wyśle 1 (uruchomi Walk).
        if (animator != null)
        {
            animator.SetFloat("Predkosc", movement.sqrMagnitude);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;
    }
}