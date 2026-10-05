using UnityEngine;

public class LockRotation : MonoBehaviour
{
    void LateUpdate()
    {
        // Ta jedna linijka sprawia, że pasek jest sztywny jak pręt.
        // Ignoruje wszelkie obroty obiektu-rodzica.
        transform.rotation = Quaternion.identity;
    }
}