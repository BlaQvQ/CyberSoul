using UnityEngine;

public class HubManager : MonoBehaviour
{
    void Start()
    {
        if (CheckpointManager.Instance != null && CheckpointManager.Instance.isReturningFromMission)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = CheckpointManager.Instance.hubReturnPosition;
            }

            // NOWE: Szukamy fotela na scenie po jego nazwie w Hierarchy
            GameObject chair = GameObject.Find("Chair_Netrunner");
            if (chair != null)
            {
                // Jeśli go znajdziemy, teleportujemy go na zapamiętaną pozycję przy panelu
                chair.transform.position = CheckpointManager.Instance.chairReturnPosition;
            }

            CheckpointManager.Instance.isReturningFromMission = false;
        }
    }
}