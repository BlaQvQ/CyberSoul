using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    private Camera mainCamera;
    public float deadZone = 0.1f;

    [Header("Elementy do obracania")]
    public Transform aimPivot;       // Tu przeciągniesz obiekt "Look"
    public Transform bodyGraphic;    // Tu przeciągniesz nowy obiekt "BodyGraphic"

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        // WYJAŚNIENIE: Przerywamy celowanie/obracanie jeśli otwarto pauzę LUB ekwipunek
        if (PauseMenu.isPaused) return;
        if (InventoryUIManager.isInventoryOpen) return; // <--- DODAJ TĘ LINIJKĘ

        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);

        mouseWorldPosition.z = 0f;
        Vector3 currentPosition = transform.position;
        currentPosition.z = 0f;

        float distance = Vector3.Distance(mouseWorldPosition, currentPosition);

        if (distance > deadZone)
        {
            Vector3 direction = mouseWorldPosition - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // 1. Płynny obrót dla celownika w pełnych 360 stopniach
            if (aimPivot != null)
            {
                aimPivot.rotation = Quaternion.Euler(0, 0, angle);
            }

            // 2. Skokowy obrót co 90 stopni TYLKO dla grafiki ciała
            if (bodyGraphic != null)
            {
                float snappedAngle = Mathf.Round(angle / 90f) * 90f;
                bodyGraphic.rotation = Quaternion.Euler(0, 0, snappedAngle);
            }
        }
    }
}