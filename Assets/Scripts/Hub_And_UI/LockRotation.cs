using UnityEngine;

public class LockRotation : MonoBehaviour
{
    void LateUpdate()
    {
        // Blokujemy rotację paska zdrowia niezależnie od obrotu rodzica
        transform.rotation = Quaternion.identity;
    }
}