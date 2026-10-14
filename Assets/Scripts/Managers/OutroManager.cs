using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class OutroManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI outroText;

    // DODANE: Tutaj podepniemy obrazek, który ma zniknąć na koniec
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

    private string[] currentStory;
    private int currentPageIndex = 0;
    private bool isShowingCredits = false;

    void Start()
    {
        int ending = 1;

        if (CheckpointManager.Instance != null)
        {
            ending = CheckpointManager.Instance.achievedEnding;
        }

        if (ending == 1) currentStory = ending1Pages;
        else if (ending == 2) currentStory = ending2Pages;
        else if (ending == 3) currentStory = ending3Pages;
        else if (ending == 4) currentStory = ending4Pages;
        else currentStory = ending1Pages;

        if (currentStory.Length > 0 && outroText != null)
        {
            outroText.text = currentStory[0];
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            AdvanceOutro();
        }
    }

    private void AdvanceOutro()
    {
        if (isShowingCredits)
        {
            SceneManager.LoadScene(mainMenuSceneName);
            return;
        }

        currentPageIndex++;

        if (currentPageIndex < currentStory.Length)
        {
            outroText.text = currentStory[currentPageIndex];
        }
        else
        {
            isShowingCredits = true;
            outroText.text = creditsText;

            // NOWE LOGIKI DLA CZARNEGO EKRANU:

            // 1. Wyłączamy obrazek u góry (kamera ma czarne tło, więc ekran robi się czarny)
            if (imageToHide != null)
            {
                imageToHide.SetActive(false);
            }

            // 2. Opcjonalnie: Centrujemy tekst idealnie na środek (wygląda to bardziej filmowo)
            if (outroText != null)
            {
                outroText.alignment = TextAlignmentOptions.Center;
            }
        }
    }
}