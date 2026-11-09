using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class OutroManager : MonoBehaviour   
{
    [Header("UI - Outro")]
    public GameObject image;
    public TextMeshProUGUI outroText;
    public string mainMenuScene="MainMenu";

    [Header("Zakończenie 1: Wzorowy pracownik")]
    [TextArea(3,5)] public string[] ending1;

    [Header("Zakończenie 2: Degradacja")]
    [TextArea(3, 5)] public string[] ending2;

    [Header("Zakończenie 3: Zdrada")]
    [TextArea(3,5)] public string[] ending3;

    [Header("Zakończenie 4: Reset umysłu")]
    [TextArea(3,5)] public string[] ending4;

    [Header("Napis końcowy")]
    public string endingText="Dziękuję za poświęcony czas w mojej grze!\n\n~ BlaQ";

    private string[] pages;
    private int currentPage=0;
    private bool showingEnding;

    private void Start()
    {
        int ending=1;
        if(CheckpointManager.Instance!=null)
        {
            ending = CheckpointManager.Instance.achievedEnding;
        }

        switch(ending)
        {
            case 2: pages = ending2; break;
            case 3: pages = ending3; break;
            case 4: pages = ending4; break;
            default: pages = ending1; break;
        }
        if(pages.Length>0 && outroText!=null)
        {
            outroText.text = pages[0];
        }
    }

    private void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            NextPage();
        }
    }

    private void NextPage()
    {
        if(showingEnding)
        {
            SceneManager.LoadScene(mainMenuScene);
            return;
        }
        currentPage++;
        if (currentPage < pages.Length)
        {
            if (outroText != null)
            {
                outroText.text = pages[currentPage];
            }
            return;
        }
        showingEnding = true;
        if(image!=null)
        {
            image.SetActive(false);
        }

        if(outroText!=null)
        {
            outroText.text = endingText;
            outroText.alignment = TextAlignmentOptions.Center;
        }
    }
}