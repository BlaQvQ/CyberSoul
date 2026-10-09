using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Klucze i Dostęp")]
    // Zmienna przechowująca informację, czy Haker ma kartę (zostawiamy to, co było)
    public bool hasCard = false;

    [Header("Zebrane Dane (Dyskietki)")]
    // Licznik zebranych paczek danych z umysłu ofiary.
    // Używamy 'public', abyś mógł podglądać w Inspektorze, czy licznik rośnie podczas testów.
    public int collectedDataPackets = 0;

    // Funkcja wywoływana z zewnątrz (przez samą dyskietkę) w momencie podniesienia.
    // To bezpieczne podejście (enkapsulacja) - dyskietka nie grzebie w zmiennych Hakera, 
    // tylko grzecznie prosi go o dodanie przedmiotu.
    public void AddDataPacket()
    {
        collectedDataPackets++;
        Debug.Log("Pobrano fragment pamięci! Aktualna ilość paczek: " + collectedDataPackets);
    }

    // Funkcja pomocnicza na przyszłość: wyczyści plecak, gdy Haker zginie 
    // lub gdy pomyślnie sprzeda dane w Hubie.
    public void ClearDataPackets()
    {
        collectedDataPackets = 0;
    }
}