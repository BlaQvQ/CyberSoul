using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Wymagane, bo używamy TextMeshPro do wyświetlania tekstu

public class IntroManager : MonoBehaviour
{
    [Header("Elementy UI")]
    // Odnośnik do tekstu na dole ekranu
    public TextMeshProUGUI storyText;

    [Header("Ustawienia Fabuły")]
    // WYJAŚNIENIE: Atrybut [TextArea] powiększa okienko wpisywania tekstu w edytorze Unity,
    // żeby wygodniej było Ci pisać długie zdania (minimum 3 linijki, maksimum 5 w widoku).
    // string[] (tablica stringów) pozwala na stworzenie listy tekstów. 
    // Każdy element to kolejna "strona" tekstu.
    [TextArea(3, 5)]
    public string[] storyPages;

    [Header("Przejście Dalej")]
    // Scena, która załaduje się po przeczytaniu całości (czyli start gry)
    public string nextSceneName = "Hub";

    // Zmienna pamiętająca, na której stronie (indeksie) aktualnie jesteśmy
    private int currentPageIndex = 0;

    void Start()
    {
        // WYJAŚNIENIE: Na starcie upewniamy się, że wpisałeś jakiś tekst w edytorze
        if (storyPages.Length > 0 && storyText != null)
        {
            // Wyświetlamy pierwszą "stronę" (element o indeksie 0)
            storyText.text = storyPages[currentPageIndex];
        }
    }

    void Update()
    {
        // WYJAŚNIENIE: W każdej klatce nasłuchujemy, czy gracz wcisnął klawisz Spacji
        if (Input.GetKeyDown(KeyCode.Space))
        {
            AdvanceStory();
        }
    }

    private void AdvanceStory()
    {
        // Zwiększamy numer strony o 1
        currentPageIndex++;

        // WYJAŚNIENIE: Sprawdzamy, czy wciąż mamy coś do pokazania na liście
        if (currentPageIndex < storyPages.Length)
        {
            // Pokazujemy kolejny tekst
            if (storyText != null)
            {
                storyText.text = storyPages[currentPageIndex];
            }
        }
        else
        {
            // WYJAŚNIENIE: Jeśli gracz "przeklikał" spacją wszystkie wpisane teksty, 
            // licznik przekroczy ilość stron i gra załaduje główną scenę.
            SceneManager.LoadScene(nextSceneName);
        }
    }
}