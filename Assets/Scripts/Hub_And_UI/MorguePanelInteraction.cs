using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class MorguePanelInteraction : MonoBehaviour
{
    public Transform netrunnerChair;
    public CorporateMissionManager corporateMissionManager;
    public float chairMovementSpeed = 5f;
    public float chairPlace =2f;
    public GameObject promptText;
    private bool playerInRange=false;
    private bool chairInMoving = false;
    private bool panelUsed = false;

    private void Start()
    {
        if(promptText!=null)
        {
            promptText.SetActive(false);
        }
    }

    private void Update()
    {
        if (!playerInRange || chairInMoving || panelUsed || !Keyboard.current.eKey.wasPressedThisFrame)
        {
            return;
        }
        if(corporateMissionManager==null || !MissionActive())
        {
            return;
        }
        panelUsed = true;
        if(promptText!=null)
        {
            promptText.SetActive(false);
        }
        StartCoroutine(MoveChair());
    }

    private static bool MissionActive()
    {
        return CheckpointManager.Instance!=null && CheckpointManager.Instance.isMissionActive && !CheckpointManager.Instance.levelCompleted;
    }

    private IEnumerator MoveChair()
    {
        chairInMoving = true;
        Vector3 place = new Vector3(transform.position.x + chairPlace, netrunnerChair.position.y, netrunnerChair.position.z);
        while(Vector3.Distance(netrunnerChair.position, place)>0.01f)
        {
            netrunnerChair.position = Vector3.MoveTowards(netrunnerChair.position, place, chairMovementSpeed * Time.deltaTime);
            yield return null;
        }

        netrunnerChair.position = place;
        chairInMoving = false;
        if(netrunnerChair.TryGetComponent(out NetrunnerChairInteraction chair))
        {
            chair.chairReady = true;
            chair.RefreshPrompt();
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(!collider.CompareTag("Player"))
        {
            return;
        }
        playerInRange =true;
        if(MissionActive() && !chairInMoving && !panelUsed && promptText!=null)
        {
            promptText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if(!collider.CompareTag("Player"))
        {
            return;
        }
        playerInRange =false;
        if(promptText!=null)
        {
            promptText.SetActive(false);
        }
    }
}