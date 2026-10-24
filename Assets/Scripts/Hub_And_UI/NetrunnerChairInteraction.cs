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

    [Header("Interfejs (UI)")]
    public GameObject promptText;

    private bool plrNear = false;
    private bool loadingLevel = false;

    // Nowa zmienna blokująca fotel do czasu przyjazdu
    [HideInInspector] public bool isChairReady = false;

    void Start()
    {
        if (promptText != null) promptText.SetActive(false);
    }

    void Update()
    {
        if (plrNear && Input.GetKeyDown(KeyCode.E) && !loadingLevel)
        {
            if (CheckpointManager.Instance != null && CheckpointManager.Instance.isMissionActive)
            {
                if (isChairReady) // Wymagamy, aby fotel podjechał na miejsce
                {
                    if (promptText != null) promptText.SetActive(false);
                    StartCoroutine(StartJackIn());
                }
                else
                {
                    Debug.Log("Fotel nie jest gotowy! Użyj odpowiedniego panelu.");
                }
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

    // Ta funkcja pozwala panelowi wymusić pokazanie [E], 
    // jeśli gracz stoi obok fotela w momencie jego przyjazdu
    public void RefreshPrompt()
    {
        if (plrNear && CheckpointManager.Instance != null && CheckpointManager.Instance.isMissionActive && !loadingLevel && isChairReady)
        {
            if (promptText != null) promptText.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrNear = true;
            RefreshPrompt(); // Zamiast powielać kod, wywołujemy nową funkcję
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrNear = false;
            if (promptText != null) promptText.SetActive(false);
        }
    }
}