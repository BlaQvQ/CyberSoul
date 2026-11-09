using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class LevelExit : MonoBehaviour
{
    [Header("Przejście do następnej sceny hub")]
    public string nextSceneName = "Hub";

    [Header("Podsumowanie poziomu")]
    public GameObject statusObjUI;

    private bool playerExit;

    private void Update()
    {
        if(playerExit && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Exit();
        }
    }

    private void Exit()
    {
        if(statusObjUI==null)
        {
            LoadNextLevel();
            return;
        }
        statusObjUI.SetActive(true);
        Time.timeScale=0f;
    }

    public void LoadNextLevel()
    {
        Time.timeScale=1f;
        if(CheckpointManager.Instance!=null)
        {
            CheckpointManager.Instance.SetCheckpoint(transform.position);
            CheckpointManager.Instance.isReturningFromMission=true;
            CheckpointManager.Instance.hasCheckpoint=false;
            CheckpointManager.Instance.levelCompleted = true;
        }
        SceneManager.LoadScene(nextSceneName);
    }

    private void OnMouseDown()
    {
        if(playerExit)
        {
            Exit();
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            playerExit = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            playerExit=false;
        }
    }
}