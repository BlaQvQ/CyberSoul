using UnityEngine;

public class HubManager : MonoBehaviour
{
    void Start()
    {
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.isReturningFromMission)
        {
            GameObject plrObj = GameObject.FindGameObjectWithTag("Player");
            if (plrObj != null)
            {
                plrObj.transform.position = CheckpointManager.Instance.hubReturnPosition;
            }

            GameObject chairObj = GameObject.Find("Chair_Netrunner");
            if (chairObj != null)
            {
                chairObj.transform.position = CheckpointManager.Instance.chairReturnPosition;
            }

            CheckpointManager.Instance.isReturningFromMission = false;
        }
    }
}