using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetrunnerChairInteraction : MonoBehaviour
{
    [Header("Ustawienia Poziomu")]
    public string levelToLoad = "Level_1";
    public float connectionDelay = 1.5f;

    [Header("Punkt Powrotu")]
    public Transform returnSpawnPoint;

    private bool isHackerNearChair = false;
    private bool isConnecting = false;

    void Update()
    {
        if (isHackerNearChair && Input.GetKeyDown(KeyCode.E) && !isConnecting)
        {
            // WYJAŚNIENIE: Pytamy o misję CheckpointManager, a nie lokalny skrypt
            if (CheckpointManager.Instance != null && CheckpointManager.Instance.isMissionActive)
            {
                StartCoroutine(ConnectToSystem());
            }
            else
            {
                Debug.Log("Brak aktywnego zlecenia. Fotel jest zablokowany.");
            }
        }
    }

    private IEnumerator ConnectToSystem()
    {
        isConnecting = true;
        Debug.Log("Podłączanie do systemu... Inicjalizacja fal mózgowych.");

        if (CheckpointManager.Instance != null && returnSpawnPoint != null)
        {
            CheckpointManager.Instance.isReturningFromMission = false;
            CheckpointManager.Instance.hubReturnPosition = returnSpawnPoint.position;
            CheckpointManager.Instance.chairReturnPosition = transform.position;

            // DODANE: Gracz pojechał na misję, więc po powrocie będzie na niego czekał mail!
            CheckpointManager.Instance.waitingForRebelDecision = true;
        }

        yield return new WaitForSeconds(connectionDelay);
        SceneManager.LoadScene(levelToLoad);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) isHackerNearChair = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) isHackerNearChair = false;
    }
}