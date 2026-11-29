using UnityEngine;
using UnityEngine.Video;

public class killzone : MonoBehaviour
{
    [Header("призыв озона")]
    public VideoPlayer vp;          // компонент VideoPlayer
    public GameObject videoscreen;  

    void Start()
    {
        if (videoscreen != null) videoscreen.SetActive(false);

        if (vp != null) vp.loopPointReached += hidevideo;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        health h = collision.GetComponentInParent<health>();
        if (h != null && !h.dead)
        {
            h.takedamage(h.maxhealth);
            playvideo();
        }
    }

    void playvideo()
    {
        if (vp == null || videoscreen == null) return;

        videoscreen.SetActive(true);
        vp.Stop();
        vp.Play();
    }

    void hidevideo(VideoPlayer source)
    {
        if (videoscreen != null) videoscreen.SetActive(false);
    }
}