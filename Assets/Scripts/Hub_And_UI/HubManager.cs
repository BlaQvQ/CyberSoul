using UnityEngine;

public class HubManager : MonoBehaviour
{
    private void Start()
    {
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        if(checkpointManager==null || !checkpointManager.isReturningFromMission)
        {
            return;
        }
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if(playerObj!=null)
        {
            playerObj.transform.position = checkpointManager.hubReturnPosition;
        }
        GameObject chairObj = GameObject.Find("Chair_Netrunner");
        if(chairObj!=null)
        {
            chairObj.transform.position = checkpointManager.chairReturnPosition;
        }
        checkpointManager.isReturningFromMission = false;
    }
}