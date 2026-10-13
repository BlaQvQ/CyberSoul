using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    [Header("Stan Misji")]
    // DODANE: Teraz to głowny, nieśmiertelny menedżer pamięta, czy masz misję
    public bool isMissionActive = false;

    [Header("Ekwipunek Globalny")]
    // DODANY KOMENTARZ: Przechowuje całkowitą ilość zebranych danych.
    // Dzięki temu, że znajduje się w Singletonie, nie zresetuje się do zera, gdy gracz zginie.
    public int savedDataPackets = 0;
    public static CheckpointManager Instance;

    [Header("Zakończenia i Wybory")]
    // WYJAŚNIENIE: Flaga sprawdzająca, czy boss został ubity.
    public bool bossDefeated = false;

    // WYJAŚNIENIE: Flaga sprawdzająca, czy gracz kliknął "Zgadzam się" w mailu od Rebeliantów.
    public bool acceptedRebelOffer = false;

    // WYJAŚNIENIE: Zmienna przechowująca, które zakończenie gracz osiągnął.
    // 0 = Brak, 1 = Sukces Korpo, 2 = Degradacja Korpo, 3 = Zdrada / Haker.
    // Dzięki temu nowa scena Outro będzie wiedziała, jaki tekst wczytać!
    public int achievedEnding = 0;

    // DODANE: Flaga sprawdzająca, czy mail czeka na decyzję
    public bool waitingForRebelDecision = false;

    [HideInInspector]
    public Vector2 lastCheckpointPosition;
    public bool hasCheckpoint = false;

    // --- NOWE ZMIENNE DO OBSŁUGI HUBU ---
    // Flaga informująca, czy gracz właśnie wraca z misji
    public bool isReturningFromMission = false;
    // Dokładna pozycja, na której ma się pojawić po powrocie
    public Vector2 hubReturnPosition;

    // NOWA ZMIENNA: Zapamięta, gdzie stał fotel przed wylotem
    public Vector3 chairReturnPosition;

    void Awake()

    {
        // Wzorzec Singleton - upewniamy się, że istnieje tylko jeden menedżer
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Funkcja wywoływana, gdy gracz dotknie checkpointu
    public void SetCheckpoint(Vector2 position)
    {
        lastCheckpointPosition = position;
        hasCheckpoint = true;
        Debug.Log("Checkpoint zapisany na pozycji: " + position);
    }

    // Funkcja teleportująca gracza po odrodzeniu
    public void MovePlayerToCheatpoint(GameObject player)
    {
        if (hasCheckpoint && player != null)
        {
            player.transform.position = lastCheckpointPosition;
        }
    }
}