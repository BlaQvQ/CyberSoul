using UnityEngine;

public class LockRotation : MonoBehaviour
{
    // Zmienna, która zapamięta początkową odległość paska od środka Bakterii.
    private Vector3 startOffset;

    void Start()
    {
        // Na samym starcie gry obliczamy i zapisujemy, jak daleko (i w którym kierunku) 
        // pasek jest naturalnie odsunięty od Bakterii.
        startOffset = transform.position - transform.parent.position;
    }

    void LateUpdate()
    {
        // 1. Zatrzymujemy obrót (pasek zawsze leży idealnie poziomo).
        transform.rotation = Quaternion.identity;

        // 2. Nadpisujemy pozycję paska.
        // Bierzemy aktualną pozycję Bakterii i dodajemy do niej nasz zamrożony dystans.
        // Dzięki temu pasek ignoruje "orbitowanie" i zawsze wisi dokładnie nad wrogiem.
        transform.position = transform.parent.position + startOffset;
    }
}