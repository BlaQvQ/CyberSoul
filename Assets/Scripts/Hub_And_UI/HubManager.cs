using UnityEngine;
using System.Collections;

public class HubManager : MonoBehaviour
{
    public GameObject cameraMachine;
    public CanvasGroup fadeScreen;
    public float fadeDuration = 1f;
    private IEnumerator Start()
    {
        if(fadeScreen!=null)
        {
            fadeScreen.alpha = 1f;
        }
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        if(checkpointManager!=null && checkpointManager.isReturningFromMission)
        {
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

        if(playerObj!=null && cameraMachine!=null)
        {
            Vector3 cameraPosition = cameraMachine.transform.position;
            cameraMachine.transform.position = new Vector3(playerObj.transform.position.x, playerObj.transform.position.y, cameraPosition.z);
        }

        for(int i=0;i<5;i++)
        {
            yield return new WaitForEndOfFrame();
        }
        yield return new WaitForSeconds(0.1f);
        if(fadeScreen!=null)
        {
            while(fadeScreen.alpha>0f)
            {
                fadeScreen.alpha = Mathf.MoveTowards(fadeScreen.alpha, 0f, Time.deltaTime/fadeDuration);
                yield return null;
            }
        }
    }
}