using UnityEngine;

public class TerminalInteraction : MonoBehaviour
{
    [Header("Główny ekran systemu korporacyjnego")]
    public GameObject corporateSystemInterface;

    [Header("Sterowanie Hakera (Do zablokowania)")]
    // Zmienna przechowująca skrypt poruszania się. Używamy MonoBehaviour, 
    // aby móc tu przeciągnąć dowolny skrypt odpowiadający za ruch (np. PlayerMovement).
    public MonoBehaviour hackerMovementScript;

    private bool isHackerInAccessZone = false;

    void Update()
    {
        if (isHackerInAccessZone && Input.GetKeyDown(KeyCode.E))
        {
            if (corporateSystemInterface != null)
            {
                corporateSystemInterface.SetActive(true);

                // Kiedy wchodzimy do terminala, natychmiast wyłączamy skrypt ruchu Hakera,
                // aby postać "siedziała" w miejscu.
                if (hackerMovementScript != null)
                {
                    hackerMovementScript.enabled = false;
                }
            }
        }
    }

    // NOWA FUNKCJA: Została oznaczona jako 'public', aby przycisk w edytorze Unity
    // miał do niej dostęp i mógł ją wywołać po kliknięciu myszką.
    public void DisconnectFromSystem()
    {
        if (corporateSystemInterface != null)
        {
            // Zamykamy ekran komputera
            corporateSystemInterface.SetActive(false);

            // Ponownie włączamy skrypt ruchu, aby Haker mógł wstać od biurka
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