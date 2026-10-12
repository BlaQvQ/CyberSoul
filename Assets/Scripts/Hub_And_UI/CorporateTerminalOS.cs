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

            // WYJAŚNIENIE: Odpytujemy nieśmiertelnego menedżera, z czym wrócił gracz
            if (CheckpointManager.Instance != null)
            {
                bool isActive = CheckpointManager.Instance.isMissionActive;
                int packets = CheckpointManager.Instance.savedDataPackets;

                if (isActive && packets > 0)
                {
                    if (buttonAccept != null) buttonAccept.SetActive(false);
                    if (buttonSubmit != null) buttonSubmit.SetActive(true);
                }
                else if (isActive)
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