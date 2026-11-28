using UnityEngine;
using UnityEngine.UI;
using System.Text;
using TMPro;
using UnityEngine.InputSystem;

public class InventoryUIManager : MonoBehaviour
{
    [Header("EkwipunekUI")]
    public GameObject inventoryPanel;
    public TextMeshProUGUI dataPacketText;

    [Header("Karta klucz do terminala")]
    public TextMeshProUGUI keyCardBridgeStatusText;

    [Header("Stan dyskietki")]
    public TextMeshProUGUI dataPacketStatusText;

    [Header("Podgląd zawartości dyskietek")]
    public GameObject filePreviewPanel;
    public TextMeshProUGUI filePreviewText;
    public Image previewImage;

    [Header("Treść dyskietek")]
    public FileContent[] openedFiles = new FileContent[5];

    [Header("Dane gracza w inventory")]
    public PlayerInventory playerInventory;

    public static bool isInventoryOpen=false;
    public const float DestroyChancePercent=35f;

    public TextMeshProUGUI destroyWarningText;

    private void Start()
    {
        if(inventoryPanel!=null)
        {
            inventoryPanel.SetActive(false);
        }
        if(filePreviewPanel!=null)
        {
            filePreviewPanel.SetActive(false);
        }
        if(destroyWarningText!=null)
        {
            destroyWarningText.text ="<color=red><b>UWAGA</b></color>\nKażde otwarcie dyskietki grozi jej nieodwracalnym uszkodzeniem (ryzyko 35%), a jego wykrycie grozi poważnymi konsekwencjami wewnątrz firmy.";
        }
        isInventoryOpen =false;
    }

    private void Update()
    {
        if(isInventoryOpen && Time.timeScale==0f)
        {
            SwitchInventoryInWindow();
            return;
        }
        if(Time.timeScale!=0f && Keyboard.current.iKey.wasPressedThisFrame)
        {
            SwitchInventoryInWindow();
        }
    }

    public void SwitchInventoryInWindow()
    {
        isInventoryOpen = !isInventoryOpen;
        if(inventoryPanel!=null)
        {
            inventoryPanel.SetActive(isInventoryOpen);
        }
        if(isInventoryOpen)
        {
            UpdateUI();
        }
        else if(filePreviewPanel!=null)
        {
            filePreviewPanel.SetActive(false);
        }
    }

    public void UpdateUI()
    {
        if (playerInventory != null)
        {
            if (dataPacketText != null)
            {
                dataPacketText.text = "Zabezpieczone dane: " + playerInventory.collectedDataPackets;
            }
            if (keyCardBridgeStatusText != null)
            {
                string cardStateColor = "<color=white>Brak</color>";
                if (playerInventory.hasBridgeKeyCard)
                {
                    cardStateColor = "<color=green>ZDOBYTA</color>";
                }
                keyCardBridgeStatusText.text = "Karta dostępu: " + cardStateColor;
            }
        }
        RefreshStatusListPacket();
    }

    public void RefreshStatusListPacket()
    {
        if(dataPacketStatusText!=null && CheckpointManager.Instance!=null)
        {
            PacketStatus[] pckStatuses = CheckpointManager.Instance.packetStatuses;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<b>Status:</b>");
            for(int i=0;i<pckStatuses.Length;i++)
            {
                sb.AppendLine($"Dyskietka {i + 1} - {StatusLabel(pckStatuses[i])}");
            }
            dataPacketStatusText.text = sb.ToString();
        }
    }

    private static string StatusLabel(PacketStatus status)
    {
        switch(status)
        {
            case PacketStatus.Clean: return "<color=green>Nieuszkodzona</color>";
            case PacketStatus.Corrupted: return "<color=red>Uszkodzona</color>";
            default: return "<color=white>brak</color>";
        }
    }

    public void CheckDataFile(int index)
    {
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        if(checkpointManager==null || index<0 || index>=checkpointManager.packetStatuses.Length)
        {
            return;
        }
        if(filePreviewPanel!=null)
        {
            filePreviewPanel.SetActive(true);
        }
        switch(checkpointManager.packetStatuses[index])
        {
            case PacketStatus.Corrupted: ShowText("<color=red><b>BŁĄD ODCZYTU</b>\nDysk uległ uszkodzeniu. Nie można odczytać danych!</color>");  break;
            case PacketStatus.None: ShowText("<color=white>Brak dyskietki.</color>"); break;
            case PacketStatus.Clean: TryDecodePacket(checkpointManager, index); break;
        }
        RefreshStatusListPacket();
    }

    private void ShowText(string text)
    {
        if(filePreviewText!=null)
        {
            filePreviewText.gameObject.SetActive(true);
            filePreviewText.text = text;
        }
        if (previewImage!=null)
        {
            previewImage.gameObject.SetActive(false);
        }
    }

    private void TryDecodePacket(CheckpointManager checkpointManager, int index)
    {
        if(Random.Range(0f, 100f) <= DestroyChancePercent)
        {
            checkpointManager.packetStatuses[index] =PacketStatus.Corrupted;
            checkpointManager.savedPacketStatuses[index]=PacketStatus.Corrupted;
            ShowText("<color=red><b>AWARIA SYSTEMU</b>\nW trakcie łamania zabezpieczeń plik uległ uszkodzeniu!</color>");
            return;
        }
        if(index>=openedFiles.Length)
        {
            return;
        }
        FileContent fileContent = openedFiles[index];
        if (fileContent.image != null)
        {
            ShowImage(fileContent.image);
        }
        else if(!string.IsNullOrEmpty(fileContent.textData))
        {
            ShowText(fileContent.textData);
        }
        else
        {
            ShowText("<color=white>PLIK JEST PUSTY</color>");
        }
    }

    private void ShowImage(Sprite sprite)
    {
        if(filePreviewText!=null)
        {
            filePreviewText.gameObject.SetActive(false);
        }
        if(previewImage!=null)
        {
            previewImage.gameObject.SetActive(true);
            previewImage.sprite=sprite;
        }
    }

    public void ClosePreviewFile()
    {
        if (filePreviewPanel != null)
        {
            filePreviewPanel.SetActive(false);
        }
    }
}