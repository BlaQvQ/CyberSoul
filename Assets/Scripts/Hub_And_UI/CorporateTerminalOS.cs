using UnityEngine;

public class CorporateTerminalOS : MonoBehaviour
{
    [Header("Aplikacje Terminala")]
    public GameObject corporateMissionWindow;

    [Header("Weryfikacja Zlecenia")]
    // DODANE: Połączenie z menedżerem oraz samym przyciskiem
    public CorporateMissionManager missionManager;
    public GameObject buttonAccept;

    public void LaunchCorporateApp()
    {
        if (corporateMissionWindow != null)
        {
            // System operacyjny aktywuje okno aplikacji korporacyjnej
            corporateMissionWindow.SetActive(true);

            // DODANE: Sprawdzamy, czy misja została już podjęta
            if (missionManager != null && missionManager.isMissionActive == true)
            {
                // Jeśli tak, natychmiast wyłączamy przycisk (lub cały tekst zlecenia)
                if (buttonAccept != null)
                {
                    buttonAccept.SetActive(false);
                }
            }
        }
    }

    public void CloseCorporateApp()
    {
        if (corporateMissionWindow != null)
        {
            corporateMissionWindow.SetActive(false);
        }
    }
}