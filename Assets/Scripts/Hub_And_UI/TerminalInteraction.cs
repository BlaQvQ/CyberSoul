using UnityEngine;
using UnityEngine.InputSystem;

public class TerminalInteraction : MonoBehaviour
{
    public GameObject corporateSystemInterface;
    public GameObject panelDesktop;
    public GameObject panelCorporateApp;
    public MonoBehaviour hackerMovementManage;
    private bool playerNear;

    private void Update()
    {
        if(!playerNear || !Keyboard.current.eKey.wasPressedThisFrame || corporateSystemInterface==null)
        {
            return;
        }

        corporateSystemInterface.SetActive(true);
        if(panelDesktop!=null)
        {
            panelDesktop.SetActive(true);
        }
        if(panelCorporateApp!=null)
        {
            panelCorporateApp.SetActive(false);
        }
        if(hackerMovementManage!=null)
        {
            hackerMovementManage.enabled =false;
            if(hackerMovementManage.TryGetComponent(out Rigidbody2D playerBody))
            {
                playerBody.linearVelocity=Vector2.zero;
            }
        }
    }

    public void DisconnectFromSystem()
    {
        if(corporateSystemInterface==null)
        {
            return;
        }
        corporateSystemInterface.SetActive(false);
        if(hackerMovementManage!=null)
        {
            hackerMovementManage.enabled = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            playerNear =true;
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            playerNear =false;
        }
    }
}