using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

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

    [Header("Status Karty Dostępu")]
    public TextMeshProUGUI keycardStatusText;

    [Header("Inspekcja Danych (Zakończenie 4)")]
    public TextMeshProUGUI dataStatusText;

    [Header("Podgląd Treści Paczki (Pop-up)")]
    public GameObject filePreviewPanel;
    public TextMeshProUGUI previewText;
    public Image previewImage;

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
            SwitchInvWindow();
        }
    }

    public void SwitchInvWindow()
    {
        isInventoryOpen = !isInventoryOpen;
        if (inventoryPanel != null) inventoryPanel.SetActive(isInventoryOpen);

        if (!isInventoryOpen && filePreviewPanel != null)
        {
            filePreviewPanel.SetActive(false);
        }

        if (isInventoryOpen) UpdateUI();
    }

    public void UpdateUI()
    {
        if (playerInventory != null)
        {
            if (dataPacketText != null)
            {
                dataPacketText.text = "Zabezpieczone dane: " + playerInventory.collectedDataPackets;
            }

            if (keycardStatusText != null)
            {
                if (playerInventory.hasCard)
                {
                    keycardStatusText.text = "Karta dostępu: <color=green>ZDOBYTA</color>";
                }
                else
                {
                    keycardStatusText.text = "Karta dostępu: <color=white>Brak</color>";
                }
            }
        }

        RefreshListText();
    }

    public void InspectDataFile(int idx)
    {
        if (CheckpointManager.Instance == null) return;
        if (idx < 0 || idx >= CheckpointManager.Instance.packetStatuses.Length) return;

        PacketStatus st = CheckpointManager.Instance.packetStatuses[idx];

        if (filePreviewPanel != null) filePreviewPanel.SetActive(true);

        if (st == PacketStatus.Corrupted)
        {
            DisplayTxt("<color=red><b>[BŁĄD ODCZYTU]</b>\nPlik uległ korupcji danych. Odzyskanie informacji jest niemożliwe!</color>");
            RefreshListText();
            return;
        }

        if (st == PacketStatus.None)
        {
            DisplayTxt("<color=white>Brak nośnika. Nie zdobyłeś jeszcze tej paczki danych.</color>");
            RefreshListText();
            return;
        }

        if (st == PacketStatus.Clean)
        {
            float roll = Random.Range(0f, 100f);

            if (roll <= 15f)
            {
                // Trwała korupcja pliku w bieżącej sesji
                CheckpointManager.Instance.packetStatuses[idx] = PacketStatus.Corrupted;

                // NOWE: Trwała korupcja pliku w twardym zapisie checkpointa (blokada nadużywania śmierci)
                CheckpointManager.Instance.savedPacketStatuses[idx] = PacketStatus.Corrupted;

                Debug.Log($"Paczka {idx + 1} uległa uszkodzeniu podczas próby dekodowania!");
                DisplayTxt("<color=red><b>[AWARIA SYSTEMU]</b>\nW trakcie naruszania zabezpieczeń plik uległ uszkodzeniu!</color>");
            }
            else
            {
                Debug.Log($"Paczka {idx + 1} odszyfrowana pomyślnie.");

                if (idx < decodedFiles.Length)
                {
                    string fileTxt = decodedFiles[idx].textData;
                    Sprite fileImg = decodedFiles[idx].imageData;

                    if (fileImg != null)
                    {
                        DisplayImg(fileImg);
                    }
                    else if (!string.IsNullOrEmpty(fileTxt))
                    {
                        DisplayTxt(fileTxt);
                    }
                    else
                    {
                        DisplayTxt("<color=white>[PLIK PUSTY]</color>");
                    }
                }
            }
            RefreshListText();
        }
    }

    private void DisplayTxt(string msg)
    {
        if (previewText != null)
        {
            previewText.gameObject.SetActive(true);
            previewText.text = msg;
        }
        if (previewImage != null) previewImage.gameObject.SetActive(false);
    }

    private void DisplayImg(Sprite sp)
    {
        if (previewText != null) previewText.gameObject.SetActive(false);
        if (previewImage != null)
        {
            previewImage.gameObject.SetActive(true);
            previewImage.sprite = sp;
        }
    }

    public void CloseFilePreview()
    {
        if (filePreviewPanel != null) filePreviewPanel.SetActive(false);
    }

    private void RefreshListText()
    {
        if (dataStatusText == null || CheckpointManager.Instance == null) return;

        StringBuilder strBuilder = new StringBuilder();
        strBuilder.AppendLine("<b>Status:</b>");

        for (int i = 0; i < CheckpointManager.Instance.packetStatuses.Length; i++)
        {
            PacketStatus st = CheckpointManager.Instance.packetStatuses[i];
            string label = "";

            switch (st)
            {
                case PacketStatus.None:
                    label = "<color=white>brak paczki</color>";
                    break;
                case PacketStatus.Clean:
                    label = "<color=green>Nieuszkodzona</color>";
                    break;
                case PacketStatus.Corrupted:
                    label = "<color=red>Uszkodzona</color>";
                    break;
            }

            strBuilder.AppendLine($"Paczka {i + 1} - {label}");
        }

        dataStatusText.text = strBuilder.ToString();
    }
}