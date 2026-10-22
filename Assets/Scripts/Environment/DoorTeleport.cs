using System.Collections;
using UnityEngine;

public class DoorTeleport : MonoBehaviour
{
    [Header("Miejsce docelowe (drugie drzwi)")]
    public Transform destination;

    [Header("Kamery")]
    public GameObject virtualCamera;

    [Header("Efekt Przejścia")]
    public CanvasGroup fadeScreen;
    public float fadeSpeed = 2f;

    private bool plrInTrigger = false;
    private GameObject plrObj;
    private bool busy = false;

    void Update()
    {
        if (plrInTrigger && Input.GetKeyDown(KeyCode.E) && !busy)
        {
            if (destination != null && fadeScreen != null)
            {
                StartCoroutine(DoTeleport());
            }
        }
    }

    private IEnumerator DoTeleport()
    {
        busy = true;

        // Ściemnianie ekranu
        while (fadeScreen.alpha < 1f)
        {
            fadeScreen.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        fadeScreen.alpha = 1f;

        // Przeniesienie gracza i kamery w punkt docelowy
        plrObj.transform.position = destination.position;
        Camera.main.transform.position = new Vector3(destination.position.x, destination.position.y, Camera.main.transform.position.z);

        if (virtualCamera != null)
        {
            virtualCamera.transform.position = new Vector3(destination.position.x, destination.position.y, virtualCamera.transform.position.z);
        }

        // Odczekanie kilku klatek na aktualizację granic kamery Cinemachine
        for (int f = 0; f < 5; f++)
        {
            yield return new WaitForEndOfFrame();
        }

        yield return new WaitForSeconds(0.1f);

        // Rozjaśnianie ekranu
        while (fadeScreen.alpha > 0f)
        {
            fadeScreen.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        fadeScreen.alpha = 0f;
        busy = false;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrInTrigger = true;
            plrObj = col.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            plrInTrigger = false;
            if (!busy) plrObj = null;
        }
    }
}