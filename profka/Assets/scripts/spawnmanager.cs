using UnityEngine;

public class spawnmanager : MonoBehaviour
{
    public Transform frontspawn; // точка спавна впереди
    public Transform backspawn; // точка спавна сзади
    public Transform player1;
    public Transform player2;

    void Awake()
    {
        if (frontspawn == null || backspawn == null || player1 == null || player2 == null) return;

        bool p1front;
        if (gamemanager.lastloser == 1) p1front = true;
        else if (gamemanager.lastloser == 2) p1front = false;
        else p1front = Random.value > 0.5f;

        Vector3 p1pos = p1front ? frontspawn.position : backspawn.position;
        Vector3 p2pos = p1front ? backspawn.position : frontspawn.position;

        player1.position = p1pos;
        player2.position = p2pos;

        health h1 = player1.GetComponent<health>();
        health h2 = player2.GetComponent<health>();
        if (h1 != null) h1.setcheckpoint(p1pos);
        if (h2 != null) h2.setcheckpoint(p2pos);
    }
}