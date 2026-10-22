using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public float speed = 2f;
    private Transform plr;

    void Start()
    {
        GameObject pObj = GameObject.FindGameObjectWithTag("Player");

        if (pObj != null)
        {
            plr = pObj.transform;
        }
    }

    void Update()
    {
        if (plr == null) return;

        // Przesuwanie obiektu bezpośrednio w kierunku gracza
        transform.position = Vector2.MoveTowards(transform.position, plr.position, speed * Time.deltaTime);
    }
}