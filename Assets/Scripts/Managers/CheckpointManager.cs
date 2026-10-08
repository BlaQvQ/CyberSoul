using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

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