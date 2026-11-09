using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.InputSystem;

public class DoorTeleport : MonoBehaviour
{
    [Header("Miejsce pojawienia się w drugich drzwiach")]
    public Transform destination;

    [Header("Kamery")]
    public GameObject cameraMachine;

    [Header("Przejscie do nastepnych drzwi")]
    public CanvasGroup fadeScreen;
    public float fadeSpeed=2f;

    private GameObject playerObj;
    private bool isTeleport;
    private bool playerInsideDoor;
    public bool requiredActiveMission;

    private void Update()
    {
        if(playerInsideDoor && !isTeleport && Keyboard.current.eKey.wasPressedThisFrame && 
            destination!=null && fadeScreen!=null && CanUse() && fadeScreen.alpha==0f)
        {
            StartCoroutine(Teleport());
        }
    }
    private bool CanUse()
    {
        if (!requiredActiveMission)
        {
            return true;
        }
        return CheckpointManager.Instance.isMissionActive;
    }
    private IEnumerator Teleport()
    {
        isTeleport=true;
        yield return Fade(1f);
        playerObj.transform.position =destination.position;
        MoveToDestination(Camera.main.transform);
        if(cameraMachine!=null)
        {
            MoveToDestination(cameraMachine.transform);
            if(cameraMachine.TryGetComponent(out CinemachineVirtualCameraBase virtualCamera))
            {
                virtualCamera.PreviousStateIsValid =false;
            }
        }

        for(int i=0;i<5;i++)
        {
            yield return new WaitForEndOfFrame();
        }
        yield return new WaitForSeconds(0.1f);
        yield return Fade(0f);
        isTeleport=false;
    }

    private void MoveToDestination(Transform tran)
    {
        tran.position = new Vector3(destination.position.x, destination.position.y, tran.position.z);
    }

    private IEnumerator Fade(float value)
    {
        while (!Mathf.Approximately(fadeScreen.alpha, value))
        {
            fadeScreen.alpha = Mathf.MoveTowards(fadeScreen.alpha, value, Time.deltaTime * fadeSpeed);
            yield return null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(!collider.CompareTag("Player"))
        {
            return;
        }
        playerInsideDoor=true;
        playerObj = collider.gameObject;
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if(!collider.CompareTag("Player"))
        {
            return;
        }
        playerInsideDoor=false;
        if(!isTeleport)
        {
            playerObj = null;
        }
    }
}