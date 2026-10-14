using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CorporateMissionManager : MonoBehaviour
{
    [Header("Połączenie z Terminalem")]
    public TerminalInteraction mainTerminal;

    [Header("Interfejs Zlecenia")]
    public GameObject missionOfferPanel;
    public GameObject submitDataButton;

    public GameObject successMessagePanel;
    public GameObject demotionMessagePanel;
    public GameObject criticalWarningPanel;

    // DODANE: Panel wyświetlający ostrzeżenie o uszkodzonych danych przed wczytaniem Outro
    [Header("Zakończenie 4")]
    public GameObject corruptionMessagePanel;

    public void AcceptMission()
    {
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.isMissionActive = true;
            CheckpointManager.Instance.waitingForRebelDecision = false;
        }

        if (missionOfferPanel != null) missionOfferPanel.SetActive(false);
        if (successMessagePanel != null) successMessagePanel.SetActive(false);
        if (demotionMessagePanel != null) demotionMessagePanel.SetActive(false);
        if (criticalWarningPanel != null) criticalWarningPanel.SetActive(false);

        // DODANE: Ukrywanie panelu korupcji na start misji
        if (corruptionMessagePanel != null) corruptionMessagePanel.SetActive(false);

        if (mainTerminal != null) mainTerminal.DisconnectFromSystem();
    }

    public void SubmitDataPackets()
    {
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.isMissionActive)
        {
            StartCoroutine(ProcessEndingsRoutine());
        }
    }

    private IEnumerator ProcessEndingsRoutine()
    {
        if (submitDataButton != null) submitDataButton.SetActive(false);

        int packets = CheckpointManager.Instance.savedDataPackets;
        bool bossDead = CheckpointManager.Instance.bossDefeated;
        bool traitor = CheckpointManager.Instance.acceptedRebelOffer;

        // DODANE: Pobranie liczby uszkodzonych paczek
        int corruptedPackets = CheckpointManager.Instance.GetCorruptedCount();

        Debug.Log("Przesyłanie danych do analizy...");
        yield return new WaitForSeconds(2.0f);

        // ZAKOŃCZENIE 3: Zdrada i wirus (Najwyższy priorytet kary)
        if (traitor)
        {
            CheckpointManager.Instance.achievedEnding = 3;
            Debug.LogWarning("KRYTYCZNY BŁĄD SYSTEMU! WYKRYTO ZŁOŚLIWY KOD!");

            for (int i = 0; i < 10; i++)
            {
                if (criticalWarningPanel != null)
                {
                    criticalWarningPanel.SetActive(!criticalWarningPanel.activeSelf);
                }
                yield return new WaitForSeconds(0.4f);
            }
        }
        // DODANE ZAKOŃCZENIE 4: Formatowanie pamięci za uszkodzone pliki
        else if (corruptedPackets > 0)
        {
            CheckpointManager.Instance.achievedEnding = 4;
            Debug.LogWarning("Wykryto uszkodzone dane! Rozpoczynanie kwarantanny systemu...");

            if (corruptionMessagePanel != null) corruptionMessagePanel.SetActive(true);

            // Komunikat awaryjny wisi na ekranie 4 sekundy, budując napięcie
            yield return new WaitForSeconds(4.0f);
        }
        // ZAKOŃCZENIE 1: Złoty Pracownik
        else if (packets >= 5 && bossDead)
        {
            CheckpointManager.Instance.achievedEnding = 1;
            if (successMessagePanel != null) successMessagePanel.SetActive(true);
            yield return new WaitForSeconds(4.0f);
        }
        // ZAKOŃCZENIE 2: Degradacja
        else
        {
            CheckpointManager.Instance.achievedEnding = 2;
            if (demotionMessagePanel != null) demotionMessagePanel.SetActive(true);
            yield return new WaitForSeconds(4.0f);
        }

        // Czyszczenie pamięci misji przed wczytaniem outro
        CheckpointManager.Instance.savedDataPackets = 0;
        CheckpointManager.Instance.isMissionActive = false;
        CheckpointManager.Instance.bossDefeated = false;
        CheckpointManager.Instance.acceptedRebelOffer = false;

        // DODANE: Zresetowanie statusu dyskietek na nową misję
        for (int i = 0; i < CheckpointManager.Instance.packetStatuses.Length; i++)
        {
            CheckpointManager.Instance.packetStatuses[i] = PacketStatus.None;
        }

        // Ładujemy scenę finałową
        SceneManager.LoadScene("Outro");
    }
}