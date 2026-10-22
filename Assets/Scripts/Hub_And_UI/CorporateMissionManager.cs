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
        if (corruptionMessagePanel != null) corruptionMessagePanel.SetActive(false);

        if (mainTerminal != null) mainTerminal.DisconnectFromSystem();
    }

    public void SubmitDataPackets()
    {
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.isMissionActive)
        {
            StartCoroutine(CheckEndingSequence());
        }
    }

    private IEnumerator CheckEndingSequence()
    {
        if (submitDataButton != null) submitDataButton.SetActive(false);

        int collectedCnt = CheckpointManager.Instance.savedDataPackets;
        bool isBossKilled = CheckpointManager.Instance.bossDefeated;
        bool rebelSide = CheckpointManager.Instance.acceptedRebelOffer;
        int badFiles = CheckpointManager.Instance.GetCorruptedCount();

        Debug.Log("Przesyłanie danych do analizy...");
        yield return new WaitForSeconds(2.0f);

        // Zakończenie 3 - zdrada korporacji
        if (rebelSide)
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
        // Zakończenie 4 - uszkodzone pakiety danych
        else if (badFiles > 0)
        {
            CheckpointManager.Instance.achievedEnding = 4;
            Debug.LogWarning("Wykryto uszkodzone dane! Rozpoczynanie kwarantanny systemu...");

            if (corruptionMessagePanel != null) corruptionMessagePanel.SetActive(true);
            yield return new WaitForSeconds(4.0f);
        }
        // Zakończenie 1 - pełny sukces
        else if (collectedCnt >= 5 && isBossKilled)
        {
            CheckpointManager.Instance.achievedEnding = 1;
            if (successMessagePanel != null) successMessagePanel.SetActive(true);
            yield return new WaitForSeconds(4.0f);
        }
        // Zakończenie 2 - niepełne wykonanie zadania
        else
        {
            CheckpointManager.Instance.achievedEnding = 2;
            if (demotionMessagePanel != null) demotionMessagePanel.SetActive(true);
            yield return new WaitForSeconds(4.0f);
        }

        // Reset flag przed przejściem do sceny Outro
        CheckpointManager.Instance.savedDataPackets = 0;
        CheckpointManager.Instance.isMissionActive = false;
        CheckpointManager.Instance.bossDefeated = false;
        CheckpointManager.Instance.acceptedRebelOffer = false;

        for (int i = 0; i < CheckpointManager.Instance.packetStatuses.Length; i++)
        {
            CheckpointManager.Instance.packetStatuses[i] = PacketStatus.None;
        }

        SceneManager.LoadScene("Outro");
    }
}