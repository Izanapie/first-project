using UnityEngine;

public class checkpoint : MonoBehaviour
{
    public Transform spawnpoint; // da
    void OnTriggerEnter2D(Collider2D collision)
    {
        health h = collision.GetComponentInParent<health>();
        if (h == null || h.dead) return;
        Vector3 pos = (spawnpoint != null) ? spawnpoint.position : transform.position;
        h.setcheckpoint(pos);
    }
}
