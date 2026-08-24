using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    // Prędkość, z jaką wirus goni Hakera. Możesz ją zmieniać w Inspektorze.
    public float speed = 2f;

    // Zmienna przechowująca referencję do pozycji gracza (celu)
    private Transform player;

    void Start()
    {
        // Na samym początku gry wirus rozgląda się po scenie i szuka obiektu z tagiem "Player".
        // Kiedy go znajdzie, zapisuje jego koordynaty (Transform), aby wiedzieć, gdzie iść.
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        // Jeśli gracza nie ma na scenie (np. zginął), przerywamy działanie, aby nie wywołać błędu.
        if (player == null) return;

        // Funkcja MoveTowards płynnie przesuwa obiekt w stronę wskazanego celu.
        // Używamy Time.deltaTime, aby ruch był płynny i zależał od czasu, a nie od ilości klatek na sekundę.
        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    }
}