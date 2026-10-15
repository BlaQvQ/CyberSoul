using System.Collections;
using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    [Header("Miejsce docelowe (drugie drzwi)")]
    public Transform destination;

    [Header("Kamery")]
    public GameObject virtualCamera;

    [Header("Efekt Przejścia")]
    public CanvasGroup fadeScreen;
    public float fadeSpeed = 2f;

    private bool isPlayerInZone = false;
    private GameObject player;
    private bool isTeleporting = false;

    void Update()
    {
        if (isPlayerInZone && Input.GetKeyDown(KeyCode.E) && !isTeleporting)
        {
            if (destination != null && fadeScreen != null)
            {
                StartCoroutine(TeleportRoutine());
            }
        }
    }

    private IEnumerator TeleportRoutine()
    {
        isTeleporting = true;

        // 1. ŚCIEMNIANIE EKRANU
        // WYJAŚNIENIE: Powoli zwiększamy nieprzezroczystość aż do pełnej czerni.
        while (fadeScreen.alpha < 1f)
        {
            fadeScreen.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        // WYJAŚNIENIE: Wymuszamy twardą jedynkę na zmiennej, aby wykluczyć ułamkowe błędy przejrzystości.
        fadeScreen.alpha = 1f;

        // 2. TELEPORTACJA RĘCZNA
        // WYJAŚNIENIE: Natychmiastowo przenosimy pozycję gracza, główną kamerę oraz Cinemachine bezpośrednio w punkt docelowy.
        player.transform.position = destination.position;
        Camera.main.transform.position = new Vector3(destination.position.x, destination.position.y, Camera.main.transform.position.z);

        if (virtualCamera != null)
        {
            virtualCamera.transform.position = new Vector3(destination.position.x, destination.position.y, virtualCamera.transform.position.z);
        }

        // 3. ZAMROŻENIE W CIEMNOŚCI (Sekretny krok z Undertale)
        // WYJAŚNIENIE: Cinemachine odświeża krawędzie (Confiner) z opóźnieniem w pętli LateUpdate. 
        // Wymuszamy odczekanie 5 pełnych klatek gry w całkowitej czerni. Fizyka i kamery mają 
        // czas na zablokowanie się w granicach nowego pokoju przed rozjaśnieniem ekranu.
        for (int i = 0; i < 5; i++)
        {
            yield return new WaitForEndOfFrame();
        }

        // WYJAŚNIENIE: Dodatkowy ułamek sekundy absolutnej pauzy dla bezpieczeństwa.
        yield return new WaitForSeconds(0.1f);

        // 4. ROZJAŚNIANIE
        // WYJAŚNIENIE: Opadnięcie kurtyny następuje dopiero w momencie, gdy wirtualny świat jest w 100% załadowany i wycentrowany.
        while (fadeScreen.alpha > 0f)
        {
            fadeScreen.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        fadeScreen.alpha = 0f;
        isTeleporting = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInZone = true;
            player = collision.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInZone = false;
            if (!isTeleporting) player = null;
        }
    }
}