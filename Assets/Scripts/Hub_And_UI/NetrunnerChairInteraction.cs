using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.InputSystem;
public class NetrunnerChairInteraction : MonoBehaviour
{
    public string loadLevel = "Level_1";
    public float connectionDelay = 1.5f;
    public Transform returnToSpawnPoint;
    public GameObject promptText;
    public bool chairReady = false;
    private bool playerNear;
    private bool isLoading;

    private void Start()
    {
        if(promptText!=null)
        {
            promptText.SetActive(false);
        }
    }

    private void Update()
    {
        if(!playerNear || !Keyboard.current.eKey.wasPressedThisFrame || isLoading)
        {
            return;
        }
        if(CheckpointManager.Instance==null || !CheckpointManager.Instance.isMissionActive)
        {
            return;
        }

        if(!chairReady)
        {
            return;
        }
        if(promptText!=null)
        {
            promptText.SetActive(false);
        }
        StartCoroutine(LoadToLevel());
    }

    private IEnumerator LoadToLevel()
    {
        isLoading = true;
        CheckpointManager checkpointManager = CheckpointManager.Instance;
        if(checkpointManager!=null && returnToSpawnPoint!=null)
        {
            checkpointManager.isReturningFromMission =false;
            checkpointManager.levelLeftTime = 0f;
            checkpointManager.hubReturnPosition =returnToSpawnPoint.position;
            checkpointManager.chairReturnPosition =transform.position;
            checkpointManager.waitingForOrganizationDecision =true;
        }
        yield return new WaitForSeconds(connectionDelay);
        SceneManager.LoadScene(loadLevel);
    }

    public void RefreshPrompt()
    {
        bool canShowText = playerNear && chairReady && !isLoading && CheckpointManager.Instance != null && CheckpointManager.Instance.isMissionActive;
        if(promptText!=null && canShowText)
        {
            promptText.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(!collider.CompareTag("Player"))
        {
            return;
        }
        playerNear =true;
        RefreshPrompt();
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if(!collider.CompareTag("Player"))
        {
            return;
        }
        playerNear =false;
        if(promptText!=null)
        {
            promptText.SetActive(false);
        }
    }
}