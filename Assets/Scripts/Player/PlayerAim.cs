using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    private Camera cam;
    public float deadZone = 0.1f;

    [Header("Elementy do obracania")]
    public Transform aimPivot;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (PauseMenu.isPaused) return;
        if (InventoryUIManager.isInventoryOpen) return;

        Vector3 mouseScreen = Input.mousePosition;
        Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);

        mouseWorld.z = 0f;
        Vector3 myPos = transform.position;
        myPos.z = 0f;

        float dist = Vector3.Distance(mouseWorld, myPos);

        if (dist > deadZone)
        {
            Vector3 dir = mouseWorld - transform.position;
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            if (aimPivot != null)
            {
                aimPivot.rotation = Quaternion.Euler(0, 0, ang);
            }
        }
    }
}