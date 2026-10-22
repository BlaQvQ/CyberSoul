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

    private bool plrInRange = false;
    private bool chairBusy = false;

    void Update()
    {
        if (plrInRange && Input.GetKeyDown(KeyCode.E) && !chairBusy)
        {
            if (missionManager != null && CheckpointManager.Instance.isMissionActive)
            {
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
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrInRange = false;
        }
    }
}