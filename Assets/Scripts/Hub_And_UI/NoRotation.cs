using UnityEngine;

public class NoRotation : MonoBehaviour
{
    private void LateUpdate()
    {
        transform.rotation =Quaternion.identity;
    }
}