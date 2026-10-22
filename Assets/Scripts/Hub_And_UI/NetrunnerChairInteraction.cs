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

    private bool plrNear = false;
    private bool loadingLevel = false;

    void Update()
    {
        if (plrNear && Input.GetKeyDown(KeyCode.E) && !loadingLevel)
        {
            if (CheckpointManager.Instance != null && CheckpointManager.Instance.isMissionActive)
            {
                StartCoroutine(StartJackIn());
            }
            else
            {
                Debug.Log("Brak aktywnego zlecenia. Fotel jest zablokowany.");
            }
        }
    }

    private IEnumerator StartJackIn()
    {
        loadingLevel = true;
        Debug.Log("Podłączanie do systemu... Inicjalizacja fal mózgowych.");

        if (CheckpointManager.Instance != null && returnSpawnPoint != null)
        {
            CheckpointManager.Instance.isReturningFromMission = false;
            CheckpointManager.Instance.hubReturnPosition = returnSpawnPoint.position;
            CheckpointManager.Instance.chairReturnPosition = transform.position;
            CheckpointManager.Instance.waitingForRebelDecision = true;
        }

        yield return new WaitForSeconds(connectionDelay);
        SceneManager.LoadScene(levelToLoad);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player")) plrNear = true;
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player")) plrNear = false;
    }
}