using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [Header("Ustawienia Pokoju")]
    public GameObject[] doors;
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int enemiesToSpawn = 5;

    private bool started = false;
    private bool finished = false;
    private List<GameObject> roomMobs = new List<GameObject>();

    [Header("Zakończenie Poziomu (tylko dla ostatniego pokoju)")]
    public GameObject levelExitObject;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player") && !started)
        {
            StartBattle();
        }
    }

    void StartBattle()
    {
        started = true;

        foreach (GameObject d in doors)
        {
            d.SetActive(true);
        }

        List<Transform> freePoints = new List<Transform>(spawnPoints);

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            if (freePoints.Count == 0) break;

            int idx = Random.Range(0, freePoints.Count);
            Transform pt = freePoints[idx];
            freePoints.RemoveAt(idx);

            GameObject mob = Instantiate(enemyPrefab, pt.position, Quaternion.identity);
            roomMobs.Add(mob);
        }
    }

    void Update()
    {
        if (started && !finished)
        {
            roomMobs.RemoveAll(m => m == null);

            if (roomMobs.Count == 0)
            {
                OpenRoom();
            }
        }
    }

    void OpenRoom()
    {
        finished = true;

        foreach (GameObject d in doors)
        {
            d.SetActive(false);
        }

        if (levelExitObject != null)
        {
            levelExitObject.SetActive(true);
        }
    }
}