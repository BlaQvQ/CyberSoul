using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetrunnerChairInteraction : MonoBehaviour
{
    [Header("Powiązania Systemowe")]
    public CorporateMissionManager missionManager;

    [Header("Ustawienia Poziomu")]
    public string levelToLoad = "Level_1";
    public float connectionDelay = 1.5f;

    [Header("Punkt Powrotu")]
    public Transform returnSpawnPoint;

    private bool isHackerNearChair = false;
    private bool isConnecting = false;

    void Update()
    {
        // WYJAŚNIENIE: Bardzo dobre użycie trzech warunków (&&). Zapobiega to m.in. 
        // wielokrotnemu odpaleniu koprocedury, gdyby gracz wcisnął "E" kilka razy z rzędu.
        if (isHackerNearChair && Input.GetKeyDown(KeyCode.E) && !isConnecting)
        {
            // WYJAŚNIENIE: Skrypt sprawdza stan flagi isMissionActive z Twojego CorporateMissionManager.
            // Zablokuje interakcję, dopóki gracz nie kliknie "Akceptuj" na komputerze.
            if (missionManager != null && missionManager.isMissionActive)
            {
                StartCoroutine(ConnectToSystem());
            }
            else
            {
                Debug.Log("Brak aktywnego zlecenia. Fotel jest zablokowany.");
            }
        }
    }

    private IEnumerator ConnectToSystem()
    {
        isConnecting = true;
        Debug.Log("Podłączanie do systemu... Inicjalizacja fal mózgowych.");

        if (CheckpointManager.Instance != null && returnSpawnPoint != null)
        {
            // WYJAŚNIENIE I KOREKTA: Wcześniej miałeś tutaj "isReturningFromMission = true". 
            // Ponieważ Haker właśnie WYLATUJE na misję (a nie z niej wraca), flaga ta musi 
            // być wyłączona. Ustawiamy ją na 'true' tylko w ekranie śmierci lub wyjściu z poziomu!
            CheckpointManager.Instance.isReturningFromMission = false;

            // Zapis pozycji do odrodzenia po późniejszym powrocie
            CheckpointManager.Instance.hubReturnPosition = returnSpawnPoint.position;
            CheckpointManager.Instance.chairReturnPosition = transform.position;
        }

        // WYJAŚNIENIE: 'yield return' wstrzymuje wykonywanie tej konkretnej funkcji na 1.5 sekundy, 
        // ale nie "zamraża" całej gry (jak robiło to Time.timeScale). To świetne miejsce, 
        // żeby w przyszłości wstawić animację rozjaśniania ekranu (fade-out).
        yield return new WaitForSeconds(connectionDelay);

        SceneManager.LoadScene(levelToLoad);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // WYJAŚNIENIE: Użycie CompareTag to najwydajniejsza metoda na sprawdzanie kolizji w Unity.
        if (collision.CompareTag("Player"))
        {
            isHackerNearChair = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isHackerNearChair = false;
        }
    }
}