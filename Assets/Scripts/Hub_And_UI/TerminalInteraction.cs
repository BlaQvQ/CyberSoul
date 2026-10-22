using UnityEngine;

public class TerminalInteraction : MonoBehaviour
{
    [Header("Główny ekran systemu korporacyjnego")]
    public GameObject corporateSystemInterface;

    [Header("Wymuszanie Pulpitu po starcie")]
    public GameObject panelDesktop;
    public GameObject panelCorporateApp;

    [Header("Sterowanie Hakera (Do zablokowania)")]
    public MonoBehaviour hackerMovementScript;

    private bool canUseTerm = false;

    void Update()
    {
        if (canUseTerm && Input.GetKeyDown(KeyCode.E))
        {
            if (corporateSystemInterface != null)
            {
                corporateSystemInterface.SetActive(true);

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

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            canUseTerm = true;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            canUseTerm = false;
        }
    }
}