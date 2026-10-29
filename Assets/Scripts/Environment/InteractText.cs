using UnityEngine;
public class InteractText : MonoBehaviour
{
    [Header("Napis [E]")]
    public GameObject promptTextE;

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
        if(collider.CompareTag("Player"))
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