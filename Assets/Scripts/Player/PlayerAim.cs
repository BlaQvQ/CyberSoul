using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    private Camera cam;
    public float deadZone = 0.1f;

    [Header("Obrót celownika")]
    public Transform aimPivot;

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        if (!(Time.timeScale == 0f || PauseMenu.isPaused || InventoryUIManager.isInventoryOpen))
        {
            Vector3 mouseScreen = Mouse.current.position.ReadValue();
            Vector3 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);

            mouseWorld.z =0f;
            Vector3 myPosition =transform.position;
            if(aimPivot!=null)
            {
                myPosition = aimPivot.position;
            }
            myPosition.z = 0f;

            float distance =Vector3.Distance(mouseWorld, myPosition);

            if(distance > deadZone)
            {
                Vector3 direction = mouseWorld - myPosition;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                if(aimPivot!=null)
                {
                    aimPivot.rotation =Quaternion.Euler(0f, 0f, angle);
                }
            }
        }
    }
}