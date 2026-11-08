using UnityEngine;
using UnityEngine.SceneManagement;

public class EmailAppManager : MonoBehaviour
{
    [Header("Aplikacja poczty")]
    public GameObject emailPanel;
    public GameObject notification;

    public void OpenEmailApp()
    {
        if(notification==null || !notification.activeSelf)
        {
            return;
        }
        if(emailPanel!=null)
        {
            emailPanel.SetActive(true);
        }
        notification.SetActive(false);
    }

    private void OnEnable()
    {
        if (emailPanel != null)
        {
            emailPanel.SetActive(false);
        }
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        bool hasDataToSell = checkpointManager != null && checkpointManager.savedDataPackets > 0 && checkpointManager.levelCompleted;
        if (hasDataToSell && checkpointManager.isMissionActive && checkpointManager.waitingForOrganizationDecision && SceneManager.GetActiveScene().name == "Hub")
        {
            if (notification != null)
            {
                notification.SetActive(true);
            }
        }
        else
        {
            if (notification != null)
            {
                notification.SetActive(false);
            }
        }
    }

    private void AnswerOrganization(bool agree)
    {
        if(CheckpointManager.Instance!=null)
        {
            CheckpointManager.Instance.acceptedOrganizationOffer =agree;
            CheckpointManager.Instance.waitingForOrganizationDecision=false;
        }

        if(emailPanel!=null)
        {
            emailPanel.SetActive(false);
        }
    }

    public void AcceptOrganizationOffer()
    {
        AnswerOrganization(true);
    }

    public void RejectOrganizationOffer()
    {
        AnswerOrganization(false);
    }
}