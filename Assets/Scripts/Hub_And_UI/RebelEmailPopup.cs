using UnityEngine;

public class RebelEmailPopup : MonoBehaviour
{
    [Header("Interfejs")]
    // Referencja do całego panelu wiadomości (żeby skrypt mógł go ukryć po wyborze)
    public GameObject emailPanel;

    // WYJAŚNIENIE: OnEnable to funkcja wbudowana w Unity. Odpala się automatycznie 
    // ZA KAŻDYM RAZEM, gdy włączasz obiekt, do którego przypięto ten skrypt (np. Pulpit).
    void OnEnable()
    {
        // Sprawdzamy, czy gracz wrócił z aktywnej misji
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.isMissionActive)
        {
            // Wymuszamy pokazanie maila od rebeliantów
            if (emailPanel != null) emailPanel.SetActive(true);
        }
        else
        {
            // Jeśli dopiero wszedł do gry (nie ma misji), poczta pozostaje ukryta
            if (emailPanel != null) emailPanel.SetActive(false);
        }
    }

    // Funkcja podpinana pod przycisk "Zgadzam się / Pobierz wirusa"
    public void AcceptRebelOffer()
    {
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.acceptedRebelOffer = true;
        }

        // Zamykamy okno poczty, gracz może teraz wejść w aplikację korporacyjną
        if (emailPanel != null) emailPanel.SetActive(false);
    }

    // Funkcja podpinana pod przycisk "Ignoruj / Usuń wiadomość"
    public void DeclineRebelOffer()
    {
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.acceptedRebelOffer = false;
        }

        if (emailPanel != null) emailPanel.SetActive(false);
    }
}