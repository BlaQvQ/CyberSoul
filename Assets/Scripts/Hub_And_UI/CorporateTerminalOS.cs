using UnityEngine;

public class CorporateTerminalOS : MonoBehaviour
{
    [Header("Aplikacje Terminala")]
    public GameObject corporateMissionWindow;

    [Header("Przyciski")]
    public GameObject buttonAccept;
    public GameObject buttonSubmit;

    public void LaunchCorporateApp()
    {
        if (corporateMissionWindow != null)
        {
            corporateMissionWindow.SetActive(true);

            if (CheckpointManager.Instance != null)
            {
                bool missionOn = CheckpointManager.Instance.isMissionActive;
                int pktCount = CheckpointManager.Instance.savedDataPackets;

                if (missionOn && pktCount > 0)
                {
                    if (buttonAccept != null) buttonAccept.SetActive(false);
                    if (buttonSubmit != null) buttonSubmit.SetActive(true);
                }
                else if (missionOn)
                {
                    if (buttonAccept != null) buttonAccept.SetActive(false);
                    if (buttonSubmit != null) buttonSubmit.SetActive(false);
                }
                else
                {
                    if (buttonAccept != null) buttonAccept.SetActive(true);
                    if (buttonSubmit != null) buttonSubmit.SetActive(false);
                }
            }
        }
    }

    public void CloseCorporateApp()
    {
        if (corporateMissionWindow != null) corporateMissionWindow.SetActive(false);
    }
}