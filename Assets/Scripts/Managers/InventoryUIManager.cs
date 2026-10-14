using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

// DODANE: Nowa struktura. Dzięki niej w Inspektorze zobaczysz ładną listę 5 plików.
[System.Serializable]
public struct FileContent
{
    [TextArea(3, 5)]
    [Tooltip("Wpisz tu tekst, jeśli paczka ma być dokumentem tekstowym.")]
    public string textData;

    [Tooltip("Przeciągnij tu grafikę, jeśli paczka ma być obrazkiem/zdjęciem.")]
    public Sprite imageData;
}

public class InventoryUIManager : MonoBehaviour
{
    [Header("Elementy Interfejsu")]
    public GameObject inventoryPanel;
    public TextMeshProUGUI dataPacketText;

    [Header("Inspekcja Danych (Zakończenie 4)")]
    public TextMeshProUGUI dataStatusText;

    [Header("Podgląd Treści Paczki (Pop-up)")]
    public GameObject filePreviewPanel;
    public TextMeshProUGUI previewText;
    public Image previewImage;

    // ZMIENIONE: Zamiast dwóch osobnych, mylących tablic, mamy jedną czytelną listę
    [Header("Zawartość Fabularna (5 Paczek)")]
    public FileContent[] decodedFiles = new FileContent[5];

    [Header("Odnośnik do Danych")]
    public PlayerInventory playerInventory;

    public static bool isInventoryOpen = false;

    void Start()
    {
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
        if (filePreviewPanel != null) filePreviewPanel.SetActive(false);
        isInventoryOpen = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }
    }

    private void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        if (inventoryPanel != null) inventoryPanel.SetActive(isInventoryOpen);

        // DODANE: Zamykanie ekwipunku zamyka też automatycznie pop-up, jeśli był otwarty
        if (!isInventoryOpen && filePreviewPanel != null)
        {
            filePreviewPanel.SetActive(false);
        }

        if (isInventoryOpen) UpdateUI();
    }

    public void UpdateUI()
    {
        if (playerInventory != null && dataPacketText != null)
            dataPacketText.text = "Zabezpieczone dane: " + playerInventory.collectedDataPackets;

        UpdateStatusText();
    }

    public void InspectDataFile(int packetIndex)
    {
        if (CheckpointManager.Instance == null) return;
        if (packetIndex < 0 || packetIndex >= CheckpointManager.Instance.packetStatuses.Length) return;

        PacketStatus status = CheckpointManager.Instance.packetStatuses[packetIndex];

        // Otwieramy okno pop-up
        if (filePreviewPanel != null) filePreviewPanel.SetActive(true);

        // 1. BLOKADA ODCZYTU (USZKODZONA PACZKA)
        if (status == PacketStatus.Corrupted)
        {
            ShowTextOnly("<color=red><b>[BŁĄD ODCZYTU]</b>\nPlik uległ korupcji danych. Odzyskanie informacji jest niemożliwe!</color>");
            UpdateStatusText();
            return;
        }

        // 2. BRAK PACZKI
        if (status == PacketStatus.None)
        {
            ShowTextOnly("<color=#888888>Brak nośnika. Nie zdobyłeś jeszcze tej paczki danych.</color>");
            UpdateStatusText();
            return;
        }

        // 3. PRÓBA ODSZYFROWANIA (CZYSTA PACZKA)
        if (status == PacketStatus.Clean)
        {
            float chance = Random.Range(0f, 100f);

            if (chance <= 15f) // Pech! Paczka ulega uszkodzeniu
            {
                CheckpointManager.Instance.packetStatuses[packetIndex] = PacketStatus.Corrupted;
                Debug.Log($"Paczka {packetIndex + 1} uległa uszkodzeniu podczas próby dekodowania!");
                ShowTextOnly("<color=red><b>[AWARIA SYSTEMU]</b>\nW trakcie naruszania zabezpieczeń plik uległ uszkodzeniu!</color>");
            }
            else // Sukces!
            {
                Debug.Log($"Paczka {packetIndex + 1} odszyfrowana pomyślnie.");

                if (packetIndex < decodedFiles.Length)
                {
                    string txt = decodedFiles[packetIndex].textData;
                    Sprite img = decodedFiles[packetIndex].imageData;

                    // JEŚLI PACZKA MA OBRAZEK -> Pokazuje obrazek, wyłącza tekst
                    if (img != null)
                    {
                        ShowImageOnly(img);
                    }
                    // JEŚLI PACZKA MA TEKST -> Pokazuje tekst, wyłącza obrazek
                    else if (!string.IsNullOrEmpty(txt))
                    {
                        ShowTextOnly(txt);
                    }
                    else // Jeśli zapomnisz coś wpisać w edytorze
                    {
                        ShowTextOnly("<color=#888888>[PLIK PUSTY]</color>");
                    }
                }
            }
            UpdateStatusText();
        }
    }

    // Pomocnicza funkcja wyłączająca obrazek i pokazująca sam tekst
    private void ShowTextOnly(string message)
    {
        if (previewText != null)
        {
            previewText.gameObject.SetActive(true);
            previewText.text = message;
        }
        if (previewImage != null) previewImage.gameObject.SetActive(false);
    }

    // Pomocnicza funkcja wyłączająca tekst i pokazująca sam obrazek
    private void ShowImageOnly(Sprite sprite)
    {
        if (previewText != null) previewText.gameObject.SetActive(false);
        if (previewImage != null)
        {
            previewImage.gameObject.SetActive(true);
            previewImage.sprite = sprite;
        }
    }

    public void CloseFilePreview()
    {
        if (filePreviewPanel != null) filePreviewPanel.SetActive(false);
    }

    private void UpdateStatusText()
    {
        if (dataStatusText == null || CheckpointManager.Instance == null) return;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<b>Status:</b>");

        for (int i = 0; i < CheckpointManager.Instance.packetStatuses.Length; i++)
        {
            PacketStatus status = CheckpointManager.Instance.packetStatuses[i];
            string statusFormatted = "";

            switch (status)
            {
                case PacketStatus.None:
                    statusFormatted = "<color=#888888>brak paczki</color>";
                    break;
                case PacketStatus.Clean:
                    statusFormatted = "<color=green>Nieuszkodzona</color>";
                    break;
                case PacketStatus.Corrupted:
                    statusFormatted = "<color=red>Uszkodzona</color>";
                    break;
            }

            sb.AppendLine($"paczka{i + 1} - {statusFormatted}");
        }

        dataStatusText.text = sb.ToString();
    }
}