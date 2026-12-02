using UnityEngine;
using System.Collections;

public class swap : MonoBehaviour
{
    public Transform p1;
    public Transform p2;
    public float interval = 9f;
    public AudioSource sfx;
    public AudioClip swapsound;

    void Start()
    {
        StartCoroutine(swaploop());
    }

    IEnumerator swaploop()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(interval);

            if (p1 != null && p2 != null && p1.gameObject.activeInHierarchy && p2.gameObject.activeInHierarchy)
            {
                Vector3 tmp = p1.position;
                p1.position = p2.position;
                p2.position = tmp;

                if (sfx != null && swapsound != null) sfx.PlayOneShot(swapsound);
            }
        }
    }
}