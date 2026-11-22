using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour
{
    public GameObject deathPanel;
    public static bool isOpen= false;

    private void Start()
    {
        isOpen = false;
        Time.timeScale = 1f;
        if (deathPanel != null)
        {
            deathPanel.SetActive(false);
        }
    }
    private void Update()
    {
        if (isOpen && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isOpen = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void Show()
    {
        if(deathPanel != null)
        {
            deathPanel.SetActive(true);
        }
        Time.timeScale=0f;
        isOpen=true;
    }
}
