using UnityEngine;

public class LevelExit : MonoBehaviour
{
    // Zmienna przechowująca nasz ekran zwycięstwa (przypisujemy w Inspektorze)
    public GameObject levelCompletePanel;

    // OnMouseDown to specjalna funkcja Unity, która uruchamia się automatycznie, 
    // gdy gracz kliknie lewym przyciskiem myszy w obiekt z Colliderem (nasz trójkąt).
    private void OnMouseDown()
    {
        // 1. Aktywacja interfejsu zwycięstwa
        if (levelCompletePanel != null)
        {
            // Włączamy widoczność panelu z przyciskami
            levelCompletePanel.SetActive(true);
        }

        // 2. Zatrzymanie upływu czasu w grze (zatrzymuje ruch i fizykę)
        Time.timeScale = 0f;

        // 3. Zablokowanie obracania się Hakera
        // Najpierw wyszukujemy na scenie obiekt posiadający Tag "Player" (czyli Twojego Hakera)
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        // Sprawdzamy, czy udało się znaleźć gracza (zabezpieczenie przed błędem)
        if (player != null)
        {
            // Pobieramy ze znalezionego gracza komponent (skrypt) odpowiedzialny za celowanie.
            // UWAGA: Jeśli Twój skrypt od obracania nazywa się inaczej niż "PlayerAim", 
            // zmień tę nazwę w poniższych linijkach!
            PlayerAim aimScript = player.GetComponent<PlayerAim>();

            if (aimScript != null)
            {
                // Wyłączamy skrypt obracania. Dzięki temu Haker "zastygnie" w miejscu,
                // a kursor będzie służył już tylko do klikania w przyciski interfejsu.
                aimScript.enabled = false;
            }
        }
    }
}