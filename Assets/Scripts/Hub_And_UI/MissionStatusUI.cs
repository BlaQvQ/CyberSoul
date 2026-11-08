using UnityEngine;
using TMPro;

public class MissionStatusUI : MonoBehaviour
{
    public bool isHub;
    public int totalDataPackets = 5;
    private TMP_Text statusMissionText;
    private PlayerInventory playerInventory;

    private void Start()
    {
        statusMissionText = GetComponent<TMP_Text>();
        playerInventory = FindFirstObjectByType<PlayerInventory>();
    }
    private string HubStatus(CheckpointManager checkpointManager)
    {
        if (!checkpointManager.isMissionActive)
        {
            return "Odbierz zlecenie w aplikacji korporacyjnej";
        }
        if(!checkpointManager.levelCompleted)
        {
            return "Udaj się do prosektorium: schowek nr 3, fotel netrunnerski";
        }
        return "Oddaj dane w aplikacji korporacyjnej";
    }
    private string LevelStatus(CheckpointManager checkpointManager)
    {
        string text;
        if(checkpointManager.bossDefeated)
        {
            text= "Cel: udaj się do punktu ekstrakcji na środku somy";
        }
        else
        {
            text = "Cel: pokonaj głównego przeciwnika i udaj się do punktu ekstrakcji na środku somy";
        }
        string packets ="\nPakiety danych: " + playerInventory.collectedDataPackets + "/" + totalDataPackets;
        if(playerInventory.collectedDataPackets>=totalDataPackets)
        {
            packets="<color=green>" + packets + "</color>";
        }
        text+="\n" + packets;
        if(playerInventory.hasBridgeKeyCard)
        {
            text += "\n<color=green>Obowiązkowe: Karta dostępu do mostu — zdobyta</color>";
        }
        else
        {
            text+= "\nObowiązkowe: Karta dostępu do mostu — brak";
        }
        return text;
    }
    private void Update()
    {
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        if(checkpointManager==null)
        {
            return;
        }
        if(isHub)
        {
            statusMissionText.text = HubStatus(checkpointManager);
        }
        else
        {
            statusMissionText.text = LevelStatus(checkpointManager);
        }
    }
}
