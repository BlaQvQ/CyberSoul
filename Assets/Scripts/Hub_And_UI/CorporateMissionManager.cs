using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CorporateMissionManager : MonoBehaviour
{
    [Header("Terminal komputerowy")]
    public TerminalInteraction terminal;

    [Header("Zlecenie misji")]
    public GameObject missionOfferPanel;
    public GameObject submitButton;

    public GameObject successMessagePanel;
    public GameObject degradationMessagePanel;
    public GameObject criticalMessagePanel;
    public GameObject corruptionMessagePanel;

    private void Hide(GameObject panel)
    {
        if(panel!=null)
        {
            panel.SetActive(false);
        }
    }

    public void AcceptMission()  
    {
        CheckpointManager checkpointManager=CheckpointManager.Instance;  
        if(checkpointManager!=null) 
        {
            checkpointManager.isMissionActive =true;
            checkpointManager.waitingForOrganizationDecision=false;
        }
        Hide(missionOfferPanel);
        Hide(successMessagePanel);
        Hide(degradationMessagePanel);
        Hide(criticalMessagePanel);
        Hide(corruptionMessagePanel);
        if(terminal!=null)
        {
            terminal.DisconnectFromSystem();
        }
    }

    private IEnumerator ShowPanel(GameObject panel, float seconds)
    {
        if(panel!=null)
        {
            panel.SetActive(true);
        }
        yield return new WaitForSeconds(seconds);
    }

    private IEnumerator SetEnding()
    {
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        Hide(submitButton);
        bool sidedWithOrganization =checkpointManager.acceptedOrganizationOffer && checkpointManager.savedDataPackets > 0;
        int corruptedPackets =checkpointManager.GetCorruptedCount();
        bool fullSuccess =checkpointManager.savedDataPackets >= 5 && checkpointManager.bossDefeated;
        yield return new WaitForSeconds(2.0f);

        if(sidedWithOrganization)
        {
            checkpointManager.achievedEnding =3;
            for(int i=0;i<10;i++)
            {
                if(criticalMessagePanel!=null)
                {
                    criticalMessagePanel.SetActive(!criticalMessagePanel.activeSelf);
                }
                yield return new WaitForSeconds(0.4f);
            }
        }
        else if(corruptedPackets>0)
        {
            checkpointManager.achievedEnding=4;
            yield return ShowPanel(corruptionMessagePanel, 4.0f);
        }
        else if(fullSuccess)
        {
            checkpointManager.achievedEnding=1;
            yield return ShowPanel(successMessagePanel, 4.0f);
        }
        else
        {
            checkpointManager.achievedEnding= 2;
            yield return ShowPanel(degradationMessagePanel, 4.0f);
        }
        checkpointManager.savedDataPackets=0;
        checkpointManager.isMissionActive =false;
        checkpointManager.bossDefeated =false;
        checkpointManager.levelCompleted = false;
        checkpointManager.acceptedOrganizationOffer =false;

        for(int i=0;i<checkpointManager.packetStatuses.Length;i++)
        {
            checkpointManager.packetStatuses[i] = PacketStatus.None;
        }

        SceneManager.LoadScene("Outro");

    }

    public void SubmitDataToCorporation()
    {
        if(CheckpointManager.Instance!=null && CheckpointManager.Instance.levelCompleted && CheckpointManager.Instance.isMissionActive)
        {
            StartCoroutine(SetEnding());
        }
    }
}