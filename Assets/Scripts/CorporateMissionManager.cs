using System.Collections;
using UnityEngine;

public class CorporateMissionManager : MonoBehaviour
{
    [Header("Infrastruktura Prosektorium")]
    // Referencja do fizycznego obiektu fotela, który będzie się poruszał
    public Transform netrunnerChair;

    // Punkt docelowy, do którego fotel ma podjechać (np. Panel_3)
    public Transform targetMorguePanel;

    // Sędzia prędkości – jak szybko fotel sunie po szynach do schowka
    public float chairMoveSpeed = 5f;

    [Header("Połączenie z Terminalem")]
    // Potrzebujemy dostępu do poprzedniego skryptu, aby wywołać funkcję wylogowania
    public TerminalInteraction mainTerminal;

    // Funkcja wywoływana po kliknięciu przycisku "Akceptuj Zlecenie"
    public void AcceptMissionAndMoveChair()
    {
        // 1. Zamykamy system korporacyjny i odblokowujemy ruch Hakera
        if (mainTerminal != null)
        {
            mainTerminal.DisconnectFromSystem();
        }

        // 2. Uruchamiamy proces płynnego przesuwu fotela netrunnerskiego
        if (netrunnerChair != null && targetMorguePanel != null)
        {
            // StartCoroutine pozwala na płynne, rozłożone w czasie wykonywanie kodu
            StartCoroutine(MoveChairSmoothly());
        }
    }

    // Korutyna odpowiadająca za fizyczny ruch fotela w świecie gry
    private IEnumerator MoveChairSmoothly()
    {
        // Pętla działa tak długo, aż fotel nie dojedzie do celu (dystans > 0.01f)
        while (Vector3.Distance(netrunnerChair.position, targetMorguePanel.position) > 0.01f)
        {
            // MoveTowards płynnie przesuwa obiekt z punktu A do punktu B z określoną prędkością
            netrunnerChair.position = Vector3.MoveTowards(
                netrunnerChair.position,
                targetMorguePanel.position,
                chairMoveSpeed * Time.deltaTime
            );

            // Czekamy do następnej klatki gry, aby pętla nie wykonała się natychmiastowo
            yield return null;
        }

        // Zabezpieczenie: na samym końcu precyzyjnie "dociągamy" fotel do punktu docelowego
        netrunnerChair.position = targetMorguePanel.position;
    }
}