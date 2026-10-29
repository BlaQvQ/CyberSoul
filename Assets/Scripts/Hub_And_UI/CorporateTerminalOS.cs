using UnityEngine;

public class CorporateTerminalOS : MonoBehaviour
{
    [Header("Aplikacje w terminalu")]
    public GameObject corporateScreenMission;

    [Header("Przyciski do akceptacji i wysłania danych")]
    public GameObject buttonAccept;
    public GameObject buttonSubmit;

    public void StartCorporationApp()
    {
        if (corporateScreenMission != null)
        {
            corporateScreenMission.SetActive(true);
            if (CheckpointManager.Instance != null)
            {
                bool missionStart =CheckpointManager.Instance.isMissionActive;
                bool levelCompleted =CheckpointManager.Instance.levelCompleted=true;
                if (missionStart && levelCompleted)
                {
                    if (buttonAccept != null)
                    {
                        buttonAccept.SetActive(false);
                    }
                    if (buttonSubmit != null)
                    {
                        buttonSubmit.SetActive(true);
                    }
                }
                else if (missionStart)
                {
                    if (buttonAccept != null)
                    {
                        buttonAccept.SetActive(false);
                    }
                    if (buttonSubmit != null)
                    {
                        buttonSubmit.SetActive(false);
                    }
                }
                else
                {
                    if (buttonAccept != null)
                    {
                        buttonAccept.SetActive(true);
                    }
                    if (buttonSubmit != null)
                    {
                        buttonSubmit.SetActive(false);
                    }
                }
            }
        }
    }

    public void CloseCorporationApp()
    {
        if(corporateScreenMission!=null)
        {
            corporateScreenMission.SetActive(false);
        }
    }
}