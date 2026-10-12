using System.Collections;
using UnityEngine;

public class CorporateMissionManager : MonoBehaviour
{
    [Header("Połączenie z Terminalem")]
    public TerminalInteraction mainTerminal;

    [Header("Interfejs Zlecenia")]
    public GameObject missionOfferPanel;
    public GameObject submitDataButton;
    public GameObject successMessagePanel;

    public void AcceptMission()
    {
        // WYJAŚNIENIE: Zapisujemy stan misji w nieśmiertelnym CheckpointManagerze!
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.isMissionActive = true;
        }

        Debug.Log("Zlecenie przyjęte.");

        if (missionOfferPanel != null) missionOfferPanel.SetActive(false);
        if (successMessagePanel != null) successMessagePanel.SetActive(false);

        if (mainTerminal != null) mainTerminal.DisconnectFromSystem();
    }

    public void SubmitDataPackets()
    {
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.savedDataPackets > 0)
        {
            StartCoroutine(ProcessDataSubmissionRoutine());
        }
    }

    private IEnumerator ProcessDataSubmissionRoutine()
    {
        int amount = CheckpointManager.Instance.savedDataPackets;

        if (submitDataButton != null) submitDataButton.SetActive(false);

        // Zdejmujemy flagi w głównym menedżerze
        CheckpointManager.Instance.savedDataPackets = 0;
        CheckpointManager.Instance.isMissionActive = false;

        Debug.Log("Przesyłanie zaszyfrowanych pakietów...");

        // Czekamy 2 sekundy (przetwarzanie)
        yield return new WaitForSeconds(2.0f);

        // Pokazujemy czerwony panel powiadomienia
        if (successMessagePanel != null) successMessagePanel.SetActive(true);

        Debug.Log("Pomyślnie przesłano " + amount + " paczek danych! Misja zakończona.");

        // WYJAŚNIENIE: Czekamy dodatkowe 4 sekundy, aby gracz zdążył przeczytać wiadomość.
        yield return new WaitForSeconds(4.0f);

        Debug.Log("Zamykanie gry...");
        // WYJAŚNIENIE: Zamyka grę po jej zbudowaniu (.exe)
        Application.Quit();

        // WYJAŚNIENIE: To zatrzyma grę, jeśli testujesz ją wewnątrz Edytora Unity
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}