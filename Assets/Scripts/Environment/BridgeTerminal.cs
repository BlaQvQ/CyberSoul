using System.Collections;
using UnityEngine;

public class BridgeTerminal : MonoBehaviour
{
    [Header("Ustawienia Mostu i Przepaści")]
    public GameObject bridgeObject;
    public GameObject killZoneObject;
    public float timeOn = 2f;
    public float timeOff = 2f;

    [Header("Interfejs (UI)")]
    public GameObject promptText;

    private bool used = false;
    private bool plrNear = false;
    private PlayerInventory plrInv;
    private KillZone pitZone;

    void Start()
    {
        if (bridgeObject != null) bridgeObject.SetActive(false);
        if (promptText != null) promptText.SetActive(false);

        if (killZoneObject != null)
        {
            killZoneObject.SetActive(true);
            pitZone = killZoneObject.GetComponent<KillZone>();

            if (pitZone != null) pitZone.isLethal = true;
        }
    }

    void Update()
    {
        if (plrNear && !used && Input.GetKeyDown(KeyCode.E))
        {
            if (plrInv != null && plrInv.hasCard)
            {
                used = true;
                if (promptText != null) promptText.SetActive(false);
                StartCoroutine(BridgeLoop());
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player") && !used)
        {
            plrNear = true;
            plrInv = col.GetComponent<PlayerInventory>();
            if (promptText != null) promptText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrNear = false;
            plrInv = null;
            if (promptText != null) promptText.SetActive(false);
        }
    }

    private IEnumerator BridgeLoop()
    {
        while (true)
        {
            // Most włączony - wyłączamy obrażenia od przepaści
            if (bridgeObject != null) bridgeObject.SetActive(true);
            if (pitZone != null) pitZone.isLethal = false;

            yield return new WaitForSeconds(timeOn);

            // Most wyłączony - przepaść znowu zabija
            if (bridgeObject != null) bridgeObject.SetActive(false);
            if (pitZone != null) pitZone.isLethal = true;

            yield return new WaitForSeconds(timeOff);
        }
    }
}