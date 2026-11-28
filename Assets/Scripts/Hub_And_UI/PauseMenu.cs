using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI pauzy")]
    public GameObject pauseMenuObjUI;

    [Header("Sceny gry")]
    public string mainMenuSceneName = "MainMenu";

    public static bool isPaused = false;

    private InventoryUIManager inventoryUIManager;

    private void Start()
    {
        if(pauseMenuObjUI!=null) 
        {
            pauseMenuObjUI.SetActive(false);
        }
        inventoryUIManager = Object.FindFirstObjectByType<InventoryUIManager>();
    }

    private void Update()
    {
        if((Time.timeScale == 0f && !isPaused) || DeathScreen.isOpen || !Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            return;
        }
        if(InventoryUIManager.isInventoryOpen && inventoryUIManager!=null)
        {
            inventoryUIManager.SwitchInventoryInWindow();
            return;
        }

        if(isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    private void Pause()
    {
        SetPaused(true);
    }

    public void Resume()
    {
        SetPaused(false);
    }

    private void SetPaused(bool paused)
    {
        if(pauseMenuObjUI!=null)
        {
            pauseMenuObjUI.SetActive(paused);
        }
        if (paused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
        isPaused = paused;
    }

    public void LoadMenu()
    {
        Time.timeScale=1f;
        isPaused = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Wyłączenie gry...");
        Application.Quit();
    }
}