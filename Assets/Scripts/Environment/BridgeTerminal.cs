using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class BridgeTerminal : MonoBehaviour
{
    [Header("Most i jego ustawienia")]
    public GameObject bridgeObject;
    public float timeOn = 2f;
    public float timeOff = 2f;

    [Header("Strefa śmierci")]
    public GameObject killZoneObject;

    [Header("Tekst nad terminalem")]
    public GameObject promptTextE;

    private PlayerInventory playerInventory;
    private bool activated;
    private bool playerNear;
    private KillZone hole;

    private void Start()
    {
        if(killZoneObject!=null)
        {
            killZoneObject.SetActive(true);
            hole = killZoneObject.GetComponent<KillZone>();
            if(hole!=null)
            {
                hole.isDeadly = true;
            }
        }
        if (bridgeObject != null)
        {
            bridgeObject.SetActive(false);
        }
        if (promptTextE != null)
        {
            promptTextE.SetActive(false);
        }
    }

    private void Update()
    {
        if (!playerNear || activated || !Keyboard.current.eKey.wasPressedThisFrame)
        {
            return;
        }
        if (playerInventory == null || !playerInventory.hasBridgeKeyCard)
        {
            return;
        }
        activated = true;
        if(promptTextE != null)
        {
            promptTextE.SetActive(false);
        }
        StartCoroutine(BridgeLoop());
    }

    private IEnumerator BridgeLoop()
    {
        while(true)
        {
            SetBridge(true);
            yield return new WaitForSeconds(timeOn);
            SetBridge(false);
            yield return new WaitForSeconds(timeOff);
        }
    }

    private void SetBridge(bool use)
    {
        if(bridgeObject!=null)
        {
            bridgeObject.SetActive(use);
        }
        if (hole != null)
        {
            hole.isDeadly = !use;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player") || activated)
        {
            return;
        }
        playerNear = true;
        playerInventory = collision.GetComponent<PlayerInventory>();
        if(promptTextE!=null)
        {
            promptTextE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player"))
        {
            return;
        }
        playerNear = false;
        playerInventory = null;
        if (promptTextE !=null)
        {
            promptTextE.SetActive(false);
        }
    }
}