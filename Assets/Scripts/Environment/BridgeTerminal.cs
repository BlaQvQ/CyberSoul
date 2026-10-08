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

    private bool isActivated = false;
    private bool isPlayerInRange = false;
    private PlayerInventory playerInventory;

    // Nowa zmienna na skrypt przepaści pod mostem
    private KillZone centerKillZoneScript;

    void Start()
    {
        // Na starcie most jest wyłączony
        if (bridgeObject != null) bridgeObject.SetActive(false);
        if (promptText != null) promptText.SetActive(false);

        // Zabezpieczenie fizyki: Pobieramy skrypt i wymuszamy, aby obiekt był zawsze włączony
        if (killZoneObject != null)
        {
            killZoneObject.SetActive(true);
            centerKillZoneScript = killZoneObject.GetComponent<KillZone>();

            // Na początku mostu nie ma, więc przepaść musi być śmiertelna
            if (centerKillZoneScript != null) centerKillZoneScript.isLethal = true;
        }
    }

    void Update()
    {
        if (isPlayerInRange && !isActivated && Input.GetKeyDown(KeyCode.E))
        {
            if (playerInventory != null && playerInventory.hasCard)
            {
                isActivated = true;
                if (promptText != null) promptText.SetActive(false);
                StartCoroutine(FlickerBridge());
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isActivated)
        {
            isPlayerInRange = true;
            playerInventory = other.GetComponent<PlayerInventory>();
            if (promptText != null) promptText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            playerInventory = null;
            if (promptText != null) promptText.SetActive(false);
        }
    }

    private IEnumerator FlickerBridge()
    {
        while (true)
        {
            // FAZA 1: Most bezpieczny
            if (bridgeObject != null) bridgeObject.SetActive(true);
            // Rozbrajamy śmiertelność przepaści – Haker może stać i nic mu nie jest
            if (centerKillZoneScript != null) centerKillZoneScript.isLethal = false;

            yield return new WaitForSeconds(timeOn);

            // FAZA 2: Most znika
            if (bridgeObject != null) bridgeObject.SetActive(false);
            // Z powrotem włączamy śmiertelność – Haker natychmiastowo ginie, jeśli tu stoi
            if (centerKillZoneScript != null) centerKillZoneScript.isLethal = true;

            yield return new WaitForSeconds(timeOff);
        }
    }
}