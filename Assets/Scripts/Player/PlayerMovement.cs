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
        // WYJAŚNIENIE: Łączymy oba warunki (pauzę i ekwipunek) w jednym miejscu.
        // Jeśli którykolwiek z nich jest aktywny, gra wchodzi w ten warunek.
        if (PauseMenu.isPaused || InventoryUIManager.isInventoryOpen)
        {
            // WYJAŚNIENIE: Musimy wymusić zatrzymanie wektora ruchu (Vector2.zero to inaczej X: 0, Y: 0).
            // Gdybyśmy tylko użyli samego "return;", zmienna "movement" zapamiętałaby ostatni 
            // wciśnięty klawisz, a funkcja FixedUpdate nadal pchałaby postać do przodu!
            movement = Vector2.zero;
            return;
        }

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