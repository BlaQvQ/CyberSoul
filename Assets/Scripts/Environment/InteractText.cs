using UnityEngine;
public class InteractText : MonoBehaviour
{
    [Header("Napis [E]")]
    public GameObject promptTextE;
    public bool isPromptVisible;
    private void Start()
    {
        SetPrompt(false);
    }

    private void SetPrompt(bool visible)
    {
        if(promptTextE != null)
        {
            promptTextE.SetActive(visible);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Player") && (!isPromptVisible || CheckpointManager.Instance.isMissionActive))
        {
            SetPrompt(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if(collider.CompareTag("Player"))
        {
            SetPrompt(false);
        }
    }
}