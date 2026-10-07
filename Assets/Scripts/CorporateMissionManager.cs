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

    // Funkcja wywoływana TYLKO przez przycisk "Akceptuj Zlecenie" na ekranie komputera
    public void AcceptMission()
    {
        // 1. Zmieniamy status w systemie na aktywny
        isMissionActive = true;
        Debug.Log("Zlecenie przyjęte. Oczekuję na interakcję ze schowkiem.");

        // 2. Wylogowujemy gracza i oddajemy mu sterowanie
        if (mainTerminal != null)
        {
            mainTerminal.DisconnectFromSystem();
        }
    }
}