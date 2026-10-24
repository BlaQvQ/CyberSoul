using UnityEngine;

public class InteractText : MonoBehaviour
{
    [Header("Przypisz tutaj tekst [E]")]
    public GameObject promptText; // Zmienna przechowująca referencję do Twojego napisu

    void Start()
    {
        // Ta funkcja wykonuje się raz na początku gry.
        // Upewniamy się, że obiekt tekstu jest przypisany, a następnie go wyłączamy (ukrywamy).
        if (promptText != null)
        {
            promptText.SetActive(false);
        }
    }

    // Ta funkcja uruchamia się automatycznie, gdy jakikolwiek obiekt wejdzie w strefę kolidera (Triggera)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Sprawdzamy, czy obiekt, który wszedł w strefę, ma tag "Player" (czyli czy to nasz Haker)
        if (collision.CompareTag("Player"))
        {
            // Jeśli to gracz, włączamy widoczność tekstu [E]
            if (promptText != null) promptText.SetActive(true);
        }
    }

    // Ta funkcja uruchamia się, gdy obiekt opuści strefę kolidera (Triggera)
    private void OnTriggerExit2D(Collider2D collision)
    {
        // Sprawdzamy, czy strefę opuścił gracz
        if (collision.CompareTag("Player"))
        {
            // Jeśli tak, ponownie ukrywamy tekst [E]
            if (promptText != null) promptText.SetActive(false);
        }
    }
}