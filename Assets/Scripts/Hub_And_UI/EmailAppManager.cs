using UnityEngine;
using UnityEngine.SceneManagement;

public class EmailAppManager : MonoBehaviour
{
    [Header("Aplikacja Poczty")]
    public GameObject emailPanel;
    public GameObject notificationIcon;

    void OnEnable()
    {
        if (emailPanel != null) emailPanel.SetActive(false);

        if (CheckpointManager.Instance != null &&
            CheckpointManager.Instance.isMissionActive &&
            CheckpointManager.Instance.waitingForRebelDecision &&
            SceneManager.GetActiveScene().name == "Hub")
        {
            if (notificationIcon != null) notificationIcon.SetActive(true);
        }
        else
        {
            if (notificationIcon != null) notificationIcon.SetActive(false);
        }
    }

    public void OpenEmailApp()
    {
        if (notificationIcon != null && notificationIcon.activeSelf)
        {
            if (emailPanel != null) emailPanel.SetActive(true);
            notificationIcon.SetActive(false);
        }
        else
        {
            Debug.Log("Skrzynka odbiorcza jest pusta.");
        }
    }

    public void AcceptRebelOffer()
    {
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.acceptedRebelOffer = true;
            CheckpointManager.Instance.waitingForRebelDecision = false;
        }
        if (emailPanel != null) emailPanel.SetActive(false);
    }

    public void DeclineRebelOffer()
    {
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.acceptedRebelOffer = false;
            CheckpointManager.Instance.waitingForRebelDecision = false;
        }
        if (emailPanel != null) emailPanel.SetActive(false);
    }
}