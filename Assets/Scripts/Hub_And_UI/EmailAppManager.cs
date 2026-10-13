using UnityEngine;
using UnityEngine.SceneManagement;

public class EmailAppManager : MonoBehaviour
{
    [Header("Aplikacja Poczty")]
    // Główne okno poczty z treścią od Rebeliantów i przyciskami
    public GameObject emailPanel;

    // Mały napis/ikonka na pulpicie (np. czerwony punkt lub "1 Nowa wiadomość!")
    public GameObject notificationIcon;

    void OnEnable()
    {
        // 1. Zawsze upewniamy się, że przy włączeniu komputera, skrzynka jest zamknięta
        if (emailPanel != null) emailPanel.SetActive(false);

        // 2. Sprawdzamy, czy gracz wrócił z misji do Hubu i czy mail od rebeliantów czeka
        if (CheckpointManager.Instance != null &&
            CheckpointManager.Instance.isMissionActive &&
            CheckpointManager.Instance.waitingForRebelDecision &&
            SceneManager.GetActiveScene().name == "Hub")
        {
            // WŁĄCZAMY POWIADOMIENIE (np. czerwoną kropkę na ikonie poczty)
            if (notificationIcon != null) notificationIcon.SetActive(true);
        }
        else
        {
            // WYŁĄCZAMY POWIADOMIENIE
            if (notificationIcon != null) notificationIcon.SetActive(false);
        }
    }

    // WYJAŚNIENIE: Tę funkcję podepniesz pod NOWY PRZYCISK na pulpicie komputera
    public void OpenEmailApp()
    {
        // Jeśli jest powiadomienie (czyli jest nowa wiadomość), otwieramy pocztę
        if (notificationIcon != null && notificationIcon.activeSelf)
        {
            if (emailPanel != null) emailPanel.SetActive(true);

            // Ukrywamy kropkę powiadomienia, bo gracz już otworzył skrzynkę
            notificationIcon.SetActive(false);
        }
        else
        {
            Debug.Log("Skrzynka odbiorcza jest pusta. (W przyszłości możesz tu pokazać panel pustej skrzynki)");
        }
    }

    // Te funkcje podpinasz pod przyciski "Akceptuj" i "Odrzuć" WNĘTRZU otwartej poczty
    public void AcceptRebelOffer()
    {
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.acceptedRebelOffer = true;
            CheckpointManager.Instance.waitingForRebelDecision = false;
        }
        if (emailPanel != null) emailPanel.SetActive(false);
    }

    public void DeclineRebelOffer()
    {
        if (CheckpointManager.Instance != null)
        {
            CheckpointManager.Instance.acceptedRebelOffer = false;
            CheckpointManager.Instance.waitingForRebelDecision = false;
        }
        if (emailPanel != null) emailPanel.SetActive(false);
    }
}