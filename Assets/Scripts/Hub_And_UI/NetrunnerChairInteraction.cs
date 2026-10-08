using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // Biblioteka wymagana do ładowania poziomów

public class NetrunnerChairInteraction : MonoBehaviour
{
    [Header("Powiązania Systemowe")]
    // Referencja do menedżera misji, by sprawdzić, czy gracz w ogóle przyjął zlecenie
    public CorporateMissionManager missionManager;

    [Header("Ustawienia Poziomu")]
    // Dokładna nazwa sceny, do której przeniesie nas fotel (wielkość liter ma znaczenie!)
    public string levelToLoad = "Level_1";

    // Czas "podłączania" przed zmianą sceny (w sekundach)
    public float connectionDelay = 1.5f;

    [Header("Punkt Powrotu")]
    // Pusty obiekt obok fotela, w którym zmaterializuje się Haker po powrocie
    public Transform returnSpawnPoint;

    // Flagi bezpieczeństwa
    private bool isHackerNearChair = false;
    private bool isConnecting = false;

    void Update()
    {
        // Sprawdzamy 3 warunki: Gracz jest blisko? Wcisnął 'E'? Nie jesteśmy już w trakcie łączenia?
        if (isHackerNearChair && Input.GetKeyDown(KeyCode.E) && !isConnecting)
        {
            // Upewniamy się, że menedżer istnieje i że zlecenie zostało faktycznie zaakceptowane
            if (missionManager != null && missionManager.isMissionActive)
            {
                // Uruchamiamy koprocedurę (płynne przejście w czasie)
                StartCoroutine(ConnectToSystem());
            }
            else
            {
                // Komunikat w konsoli, jeśli gracz próbuje usiąść bez zlecenia
                Debug.Log("Brak aktywnego zlecenia. Fotel jest zablokowany.");
            }
        }
    }

    // Koprocedura symulująca proces podłączania do umysłu
    private IEnumerator ConnectToSystem()
    {
        isConnecting = true;
        Debug.Log("Podłączanie do systemu... Inicjalizacja fal mózgowych.");

        if (CheckpointManager.Instance != null && returnSpawnPoint != null)
        {
            CheckpointManager.Instance.isReturningFromMission = true;
            CheckpointManager.Instance.hubReturnPosition = returnSpawnPoint.position;

            // NOWE: Zapisujemy obecną pozycję fotela (transform.position) do globalnej pamięci
            CheckpointManager.Instance.chairReturnPosition = transform.position;
        }

        yield return new WaitForSeconds(connectionDelay);

        SceneManager.LoadScene(levelToLoad);
    }

    // Wykrywanie wejścia w strefę fotela
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isHackerNearChair = true;
        }
    }

    // Wykrywanie wyjścia ze strefy fotela
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isHackerNearChair = false;
        }
    }
}