using UnityEngine;
public class killzone : MonoBehaviour
{
    public float respawndelay = 0.5f; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        health h = collision.GetComponentInParent<health>();
        if (h != null && !h.dead)
        {
            h.takedamage(h.maxhealth, respawndelay); 
        }
    }
}