using UnityEngine;

public class CorporateTerminalOS : MonoBehaviour
{
    [Header("Aplikacje Terminala")]
    // Referencja do okna zlecenia (Twojego Panel_CorporateApp).
    // Będziemy je dynamicznie włączać i wyłączać na wierzchu pulpitu.
    public GameObject corporateMissionWindow;

    // Funkcja wywoływana po kliknięciu ikony na pulpicie (Twój przycisk "LOL").
    public void LaunchCorporateApp()
    {
        if (corporateMissionWindow != null)
        {
            // System operacyjny aktywuje okno aplikacji korporacyjnej
            corporateMissionWindow.SetActive(true);
        }
    }

    // Funkcja wywoływana po kliknięciu krzyżyka w rogu aplikacji korporacyjnej.
    public void CloseCorporateApp()
    {
        if (corporateMissionWindow != null)
        {
            // System operacyjny ukrywa okno, odsłaniając z powrotem czysty pulpit
            corporateMissionWindow.SetActive(false);
        }
    }
}