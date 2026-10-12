using System.Collections;
using UnityEngine;

public class MorguePanelInteraction : MonoBehaviour
{
    [Header("Powiązania Systemowe")]
    // Referencja do menedżera, by upewnić się, że mamy zlecenie
    public CorporateMissionManager missionManager;

    // Obiekt fotela
    public Transform netrunnerChair;
    public float chairMoveSpeed = 5f;

    [Header("Ustawienia Parkowania")]
    // Zmienna określająca, o ile jednostek w prawo od panelu ma zatrzymać się fotel.
    // Możesz ją dowolnie modyfikować w oknie Inspector bez dotykania kodu.
    public float chairOffsetX = 2f;

    // Flagi bezpieczeństwa
    private bool isHackerNearPanel = false;
    private bool isChairMoving = false;

    void Update()
    {
        // Wykrywamy gracza w strefie ORAZ wciśnięcie klawisza E
        if (isHackerNearPanel && Input.GetKeyDown(KeyCode.E) && !isChairMoving)
        {
            if (missionManager != null && CheckpointManager.Instance.isMissionActive)
            {
                StartCoroutine(MoveChairToPanel());
            }
        }
    }

    private IEnumerator MoveChairToPanel()
    {
        isChairMoving = true;

        // KLUCZOWA ZMIANA: Docelowa pozycja w osi X to pozycja panelu DODAĆ nasz margines (chairOffsetX).
        // Oś Y i Z pozostają takie, jak w fotelu (czyli nisko przy podłodze).
        Vector3 targetPosition = new Vector3(
            transform.position.x + chairOffsetX,
            netrunnerChair.position.y,
            netrunnerChair.position.z
        );

        while (Vector3.Distance(netrunnerChair.position, targetPosition) > 0.01f)
        {
            netrunnerChair.position = Vector3.MoveTowards(
                netrunnerChair.position,
                targetPosition,
                chairMoveSpeed * Time.deltaTime
            );
            yield return null;
        }

        netrunnerChair.position = targetPosition;
        isChairMoving = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isHackerNearPanel = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isHackerNearPanel = false;
        }
    }
}