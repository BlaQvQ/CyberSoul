using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    private Camera mainCamera;
    public float deadZone = 0.1f;

    [Header("Elementy do obracania i animacji")]
    public Transform aimPivot;       // Tu zostaje obiekt "Look" (np. ramię z bronią)

    // WYJAŚNIENIE: Zmieniliśmy publiczną zmienną Transform na Animator, ponieważ 
    // ciało to teraz zbiór pikselowych klatek do wyświetlania, a nie obiekt do fizycznego kręcenia.
    public Animator animator;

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

            // 1. Płynny obrót dla celownika w pełnych 360 stopniach (broń nadal musi gładko celować za myszką)
            if (aimPivot != null)
            {
                aimPivot.rotation = Quaternion.Euler(0, 0, angle);
            }

            // 2. NOWE: Sterowanie kierunkiem patrzenia w Animatorze
            // WYJAŚNIENIE: Zamiast obracać grafikę, obliczamy czysty kierunek od gracza do myszki.
            // direction.normalized zamienia odległość na wartości od -1 do 1 (np. X: 0, Y: 1 to myszka idealnie w górze).
            // Wysyłamy te dwie liczby do Animatora. Tamtejsze "Blend Tree" automatycznie na ich podstawie 
            // wyświetli prawidłową klatkę (przód, tył, lub boki).
            if (animator != null)
            {
                Vector3 normDir = direction.normalized;
                animator.SetFloat("KierunekX", normDir.x);
                animator.SetFloat("KierunekY", normDir.y);
            }
        }
    }
}