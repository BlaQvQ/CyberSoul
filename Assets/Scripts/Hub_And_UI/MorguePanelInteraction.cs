using System.Collections;
using UnityEngine;

public class MorguePanelInteraction : MonoBehaviour
{
    [Header("Powiązania Systemowe")]
    public CorporateMissionManager missionManager;
    public Transform netrunnerChair;
    public float chairMoveSpeed = 5f;

    [Header("Ustawienia Parkowania")]
    public float chairOffsetX = 2f;

    [Header("Interfejs (UI)")]
    public GameObject promptText;

    private bool plrInRange = false;
    private bool chairBusy = false;

    // Nowa zmienna, dzięki której panel użyjemy tylko raz
    private bool isPanelUsed = false;

    void Start()
    {
        if (promptText != null) promptText.SetActive(false);
    }

    void Update()
    {
        // Sprawdzamy dodatkowo !isPanelUsed
        if (plrInRange && Input.GetKeyDown(KeyCode.E) && !chairBusy && !isPanelUsed)
        {
            if (missionManager != null && CheckpointManager.Instance.isMissionActive)
            {
                isPanelUsed = true; // Zaznaczamy, że panel został użyty
                if (promptText != null) promptText.SetActive(false);

                StartCoroutine(SlideChairRoutine());
            }
        }
    }

    private IEnumerator SlideChairRoutine()
    {
        chairBusy = true;

        Vector3 destPos = new Vector3(
            transform.position.x + chairOffsetX,
            netrunnerChair.position.y,
            netrunnerChair.position.z
        );

        while (Vector3.Distance(netrunnerChair.position, destPos) > 0.01f)
        {
            netrunnerChair.position = Vector3.MoveTowards(
                netrunnerChair.position,
                destPos,
                chairMoveSpeed * Time.deltaTime
            );
            yield return null;
        }

        netrunnerChair.position = destPos;
        chairBusy = false;

        // ---- NOWA LOGIKA: Odblokowanie fotela po dojechaniu ----
        if (netrunnerChair != null)
        {
            NetrunnerChairInteraction chairScript = netrunnerChair.GetComponent<NetrunnerChairInteraction>();
            if (chairScript != null)
            {
                chairScript.isChairReady = true; // Zezwalamy na wejście do misji
                chairScript.RefreshPrompt(); // Jeśli gracz stoi przy fotelu, pojawia się nagle [E]
            }
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrInRange = true;

            // Pokazujemy [E] na panelu TYLKO jeśli nie był jeszcze użyty
            if (CheckpointManager.Instance != null && CheckpointManager.Instance.isMissionActive && !chairBusy && !isPanelUsed)
            {
                if (promptText != null) promptText.SetActive(true);
            }
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrInRange = false;
            if (promptText != null) promptText.SetActive(false);
        }
    }
}