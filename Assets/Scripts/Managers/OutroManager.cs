using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class OutroManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI outroText;
    public GameObject imageToHide;
    public string mainMenuSceneName = "MainMenu";

    [Header("Zakończenie 1: Złoty Pracownik")]
    [TextArea(3, 5)] public string[] ending1Pages;

    [Header("Zakończenie 2: Degradacja")]
    [TextArea(3, 5)] public string[] ending2Pages;

    [Header("Zakończenie 3: Zdrada / Wirus")]
    [TextArea(3, 5)] public string[] ending3Pages;

    [Header("Zakończenie 4: Czyszczenie")]
    [TextArea(3, 5)] public string[] ending4Pages;

    [Header("Podziękowania (Napis Końcowy)")]
    [TextArea(3, 5)]
    public string creditsText = "Dziękuję za zagranie w moją grę!\n\n~ Twórca";

    private string[] activePages;
    private int pageIdx = 0;
    private bool creditsOn = false;

    void Start()
    {
        int endId = 1;

        if (CheckpointManager.Instance != null)
        {
            endId = CheckpointManager.Instance.achievedEnding;
        }

        if (endId == 1) activePages = ending1Pages;
        else if (endId == 2) activePages = ending2Pages;
        else if (endId == 3) activePages = ending3Pages;
        else if (endId == 4) activePages = ending4Pages;
        else activePages = ending1Pages;

        if (activePages.Length > 0 && outroText != null)
        {
            outroText.text = activePages[0];
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextSlide();
        }
    }

    private void NextSlide()
    {
        if (creditsOn)
        {
            SceneManager.LoadScene(mainMenuSceneName);
            return;
        }

        pageIdx++;

        if (pageIdx < activePages.Length)
        {
            outroText.text = activePages[pageIdx];
        }
        else
        {
            creditsOn = true;
            outroText.text = creditsText;

            if (imageToHide != null)
            {
                imageToHide.SetActive(false);
            }

            if (outroText != null)
            {
                outroText.alignment = TextAlignmentOptions.Center;
            }
        }
    }
}