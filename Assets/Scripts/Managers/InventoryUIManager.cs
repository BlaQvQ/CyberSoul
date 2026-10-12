using UnityEngine;
using TMPro; // Wymagane, bo korzystasz z TextMeshPro!

public class InventoryUIManager : MonoBehaviour
{
    [Header("Elementy Interfejsu")]
    // Cały panel ekwipunku (ten, który ma się pojawiać i znikać)
    public GameObject inventoryPanel;

    // Konkretny tekst, w którym wyświetlimy liczbę paczek
    public TextMeshProUGUI dataPacketText;

    [Header("Odnośnik do Danych")]
    // Wskazujemy skrypt na Hakerze, żeby UI wiedziało, skąd brać liczby
    public PlayerInventory playerInventory;

    // Flaga pamiętająca, czy okno jest obecnie otwarte
    private bool isInventoryOpen = false;

    void Start()
    {
        // Upewniamy się, że na start poziomu panel jest ukryty
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    void Update()
    {
        // Nasłuchiwanie klawisza "I"
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }
    }

    // Funkcja otwierająca/zamykająca okno
    private void ToggleInventory()
    {
        // Odwracamy stan (jeśli było true, robi się false i na odwrót)
        isInventoryOpen = !isInventoryOpen;

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(isInventoryOpen);
        }

        // Kiedy gracz otwiera ekwipunek, odświeżamy wyświetlane cyfry
        if (isInventoryOpen)
        {
            UpdateUI();

            // OPCJONALNIE: Zatrzymanie gry (pauza), gdy przeglądasz plecak.
            // Pamiętaj, że masz już bezpiecznik w broni, więc gracz nie będzie mógł strzelać!
            // Time.timeScale = 0f; 
        }
        else
        {
            // Jeśli odkomentujesz pauzę wyżej, tu musisz odkomentować wznowienie czasu:
            // Time.timeScale = 1f;
        }
    }

    // Funkcja wpisująca liczby do komponentu TextMeshPro
    public void UpdateUI()
    {
        if (playerInventory != null && dataPacketText != null)
        {
            // Możesz tu łatwo dodać maksymalną liczbę paczek, np. " / 5"
            dataPacketText.text = "Zabezpieczone dane: " + playerInventory.collectedDataPackets;
        }
    }
}