using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;

public class IntroManager : MonoBehaviour
{
    [Header("UI story text")]
    public TextMeshProUGUI storyText;

    [Header("Fabuła gry")]
    [TextArea(3, 5)]
    public string[] storyPages;

    [Header("Następna scena")]
    public string nextScene = "Hub";

    private int currentPage=0;

    private void Start()
    {
        ShowPage();
    }

    private void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame) 
        { 
            NextPage(); 
        }
    }

    private void ShowPage()
    {
        if(storyText!=null && currentPage<storyPages.Length)
        {
            storyText.text=storyPages[currentPage];
        }
    }

    private void NextPage()
    {
        currentPage++;
        if(currentPage>=storyPages.Length)
        {
            SceneManager.LoadScene(nextScene);
            return;
        }
        ShowPage();
    }
}