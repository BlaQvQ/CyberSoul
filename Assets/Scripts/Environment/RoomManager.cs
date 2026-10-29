using UnityEngine;
using System.Collections.Generic;

public class RoomManager : MonoBehaviour
{
    [Header("Główna Soma")]
    public GameObject[] doors;
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int enemiesToSpawn=5;

    [Header("Wyjście z poziomu")]
    public GameObject levelExitObject;

    private readonly List<GameObject> aliveEnemies = new List<GameObject>();
    private bool battleStarted;
    private bool roomCleared;

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player") && !battleStarted)
        {
            StartBattle();
        }
    }

    private void StartBattle()
    {
        battleStarted = true;
        SetDoors(true);
        List<Transform> unusedPoints = new List<Transform>(spawnPoints);
        int count=Mathf.Min(enemiesToSpawn,unusedPoints.Count);
        for(int i=0;i<count;i++)
        {
            int select=Random.Range(0,unusedPoints.Count);   
            aliveEnemies.Add(Instantiate(enemyPrefab,unusedPoints[select].position,Quaternion.identity));
            unusedPoints.RemoveAt(select);
        }
    }

    private void SetDoors(bool closed)
    {
        foreach(GameObject door in doors)
        {
            door.SetActive(closed);
        }
    }

    private void Update()
    {
        if(battleStarted && !roomCleared)
        {
            aliveEnemies.RemoveAll(enemy => enemy==null);
            if(aliveEnemies.Count == 0)
            {
                OpenRoom();
            }
        }
    }

    private void OpenRoom()
    {
        roomCleared=true;
        SetDoors(false);
        if(levelExitObject!=null)
        {
            levelExitObject.SetActive(true);
        }
    }
}