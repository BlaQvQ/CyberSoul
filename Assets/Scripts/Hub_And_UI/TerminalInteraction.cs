using UnityEngine;

public class TerminalInteraction : MonoBehaviour
{
    [Header("Główny ekran systemu korporacyjnego")]
    public GameObject corporateSystemInterface;

    [Header("Wymuszanie Pulpitu po starcie")]
    // DODANE: Odnośniki do konkretnych paneli, by móc je zresetować
    public GameObject panelDesktop;
    public GameObject panelCorporateApp;

    [Header("Sterowanie Hakera (Do zablokowania)")]
    public MonoBehaviour hackerMovementScript;

    private bool isHackerInAccessZone = false;

    void Update()
    {
        if (isHackerInAccessZone && Input.GetKeyDown(KeyCode.E))
        {
            if (corporateSystemInterface != null)
            {
                // Włączamy główny monitor
                corporateSystemInterface.SetActive(true);

                // DODANE: Zawsze włączamy pulpit, a wyłączamy otwarte aplikacje
                if (panelDesktop != null) panelDesktop.SetActive(true);
                if (panelCorporateApp != null) panelCorporateApp.SetActive(false);

                if (hackerMovementScript != null)
                {
                    hackerMovementScript.enabled = false;
                }
            }
        }
    }

    public void DisconnectFromSystem()
    {
        if (corporateSystemInterface != null)
        {
            corporateSystemInterface.SetActive(false);

            if (hackerMovementScript != null)
            {
                hackerMovementScript.enabled = true;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isHackerInAccessZone = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isHackerInAccessZone = false;
        }
    }
}