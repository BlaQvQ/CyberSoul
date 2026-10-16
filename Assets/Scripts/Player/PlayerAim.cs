using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    private Camera mainCamera;
    public float deadZone = 0.1f;

    [Header("Elementy do obracania")]
    public Transform aimPivot;       // Tu zostaje obiekt "Look" (ramię z bronią)

    // WYJAŚNIENIE: Zmienna referencyjna 'animator' oraz cały blok wysyłający 'normDir' do 'KierunekX/Y' zostały usunięte. 
    // Od teraz postać (jej klatki animacji) nie wie, gdzie znajduje się myszka. Wie o tym tylko broń.

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (PauseMenu.isPaused) return;
        if (InventoryUIManager.isInventoryOpen) return;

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

            // Płynny obrót dla celownika (broń celuje za myszką w pełnych 360 stopniach)
            if (aimPivot != null)
            {
                aimPivot.rotation = Quaternion.Euler(0, 0, angle);
            }
        }
    }
}