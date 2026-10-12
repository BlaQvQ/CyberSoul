using UnityEngine;

public class CorporateMissionManager : MonoBehaviour
{
    [Header("Stan Systemu")]
    // Flaga bezpieczeństwa: przechowuje informację, czy gracz aktualnie posiada zlecenie.
    // Domyślnie fałsz (brak zlecenia).
    public bool isMissionActive = false;

    [Header("Połączenie z Terminalem")]
    // Referencja do skryptu terminala biurka.
    public TerminalInteraction mainTerminal;

    [Header("Interfejs Zlecenia")]
    // DODANE: Obiekt UI ze zleceniem (np. przycisk lub cały panel), który ma zniknąć
    public GameObject missionOfferPanel;

    // Funkcja wywoływana TYLKO przez przycisk "Akceptuj Zlecenie" na ekranie komputera
    public void AcceptMission()
    {
        // 1. Zmieniamy status w systemie na aktywny
        isMissionActive = true;
        Debug.Log("Zlecenie przyjęte. Oczekuję na interakcję ze schowkiem/fotelem.");

        // DODANE: 2. Wyłączamy panel ze zleceniem (znika z ekranu)
        if (missionOfferPanel != null)
        {
            missionOfferPanel.SetActive(false);
        }

        // 3. Wylogowujemy gracza i oddajemy mu sterowanie
        if (mainTerminal != null)
        {
            mainTerminal.DisconnectFromSystem();
        }
    }
}