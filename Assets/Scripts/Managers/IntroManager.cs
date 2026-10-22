using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class IntroManager : MonoBehaviour
{
    [Header("Elementy UI")]
    public TextMeshProUGUI storyText;

    [Header("Ustawienia Fabuły")]
    [TextArea(3, 5)]
    public string[] storyPages;

    [Header("Przejście Dalej")]
    public string nextSceneName = "Hub";

    private int pageIdx = 0;

    void Start()
    {
        if (storyPages.Length > 0 && storyText != null)
        {
            storyText.text = storyPages[pageIdx];
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextPage();
        }
    }

    private void NextPage()
    {
        pageIdx++;

        if (pageIdx < storyPages.Length)
        {
            if (storyText != null)
            {
                storyText.text = storyPages[pageIdx];
            }
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}