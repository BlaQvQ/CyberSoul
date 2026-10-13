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

        Debug.Log("Przesyłanie danych do analizy...");
        yield return new WaitForSeconds(2.0f);

        // ZAKOŃCZENIE 3: Zdrada i wirus
        if (traitor)
        {
            CheckpointManager.Instance.achievedEnding = 3;
            Debug.LogWarning("KRYTYCZNY BŁĄD SYSTEMU! WYKRYTO ZŁOŚLIWY KOD!");

            // WYJAŚNIENIE: Zamiast po prostu włączyć panel i czekać 4 sekundy, 
            // tworzymy pętlę, która wykona się 10 razy.
            for (int i = 0; i < 10; i++)
            {
                if (criticalWarningPanel != null)
                {
                    // Przełączamy stan widoczności na odwrotny (jeśli był włączony - wyłącz, jeśli wyłączony - włącz)
                    criticalWarningPanel.SetActive(!criticalWarningPanel.activeSelf);
                }

                // Czekamy 0.4 sekundy przed kolejnym przełączeniem. 
                // 10 mignięć * 0.4 sekundy = dokładnie 4 sekundy czasu trwania alarmu.
                yield return new WaitForSeconds(0.4f);
            }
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

        // Czyszczenie pamięci przed wczytaniem outro
        CheckpointManager.Instance.savedDataPackets = 0;
        CheckpointManager.Instance.isMissionActive = false;
        CheckpointManager.Instance.bossDefeated = false;
        CheckpointManager.Instance.acceptedRebelOffer = false;

        // Ładujemy scenę finałową
        SceneManager.LoadScene("Outro");
    }
}