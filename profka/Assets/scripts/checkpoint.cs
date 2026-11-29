using UnityEngine;

public class checkpoint : MonoBehaviour
{
    public AudioSource sfx;
    public AudioClip checksound; // скорее всего уберу т.к. не думаю что звук чекпоинта нужен в игре но для отладки мясо

    private void OnTriggerEnter2D(Collider2D collision)
    {
        health h = collision.GetComponentInParent<health>();
        if (h != null)
        {
            h.setcheckpoint(transform.position);

            if (sfx != null && checksound != null)
            {
                sfx.PlayOneShot(checksound);
            }
        }
    }
}
