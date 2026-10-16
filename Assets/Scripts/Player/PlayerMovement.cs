using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    [Header("Animacja")]
    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (PauseMenu.isPaused || InventoryUIManager.isInventoryOpen)
        {
            movement = Vector2.zero;

            // Zatrzymujemy animację chodzenia podczas pauzy lub w ekwipunku
            if (animator != null) animator.SetFloat("Predkosc", 0f);
            return;
        }

        // Ruch lewo-prawo (A, D)
        movement.x = Input.GetAxisRaw("Horizontal");

        // Ruch góra-dół (W, S)
        movement.y = Input.GetAxisRaw("Vertical");

        movement = movement.normalized;

        if (animator != null)
        {
            // Przekazujemy prędkość, by Animator przełączał między stanem Idle a Walk
            animator.SetFloat("Predkosc", movement.sqrMagnitude);

            // WYJAŚNIENIE: Aktualizujemy parametry kierunku TYLKO wtedy, gdy gracz wciska jakiś klawisz (movement nie jest zerem).
            // Dzięki temu warunkowi, gdy puścisz klawisze (movement.sqrMagnitude == 0), skrypt przestanie wysyłać nowe wartości.
            // Animator "zapamięta" ostatnie wychylenie i postać zatrzyma się (zagra odpowiednie Idle), patrząc w dobrą stronę.
            if (movement.sqrMagnitude > 0)
            {
                animator.SetFloat("KierunekX", movement.x);
                animator.SetFloat("KierunekY", movement.y);
            }
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = movement * speed;
    }
}