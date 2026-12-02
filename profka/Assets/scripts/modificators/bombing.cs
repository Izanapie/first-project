using UnityEngine;
using System.Collections;

public class bombing : MonoBehaviour
{
    public Transform p1;
    public Transform p2;
    public LayerMask groundlayer;

    public float interval = 3.5f;
    public float radius = 2.2f;
    public int damage = 75;
    public float knockback = 18f;
    public AudioSource sfx;
    public AudioClip boomsound;

    void Start()
    {
        StartCoroutine(bombloop());
    }

    IEnumerator bombloop()
    {
        yield return new WaitForSecondsRealtime(2f);

        while (true)
        {
            Transform t = (Random.value > 0.5f) ? p1 : p2;
            if (t != null && t.gameObject.activeInHierarchy)
            {
                Vector3 pos = t.position + Vector3.right * Random.Range(-2.5f, 2.5f);
                RaycastHit2D hit = Physics2D.Raycast(pos + Vector3.up * 3f, Vector2.down, 20f, groundlayer);
                if (hit.collider != null) pos = hit.point;

                StartCoroutine(dropbomb(pos));
            }
            yield return new WaitForSecondsRealtime(interval);
        }
    }

    IEnumerator dropbomb(Vector3 center)
    {
        GameObject marker = new GameObject("BombMarker");
        LineRenderer lr = marker.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.sortingOrder = 14;
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;
        lr.startColor = Color.red;
        lr.endColor = Color.red;

        int segs = 24;
        lr.positionCount = segs + 1;
        for (int i = 0; i <= segs; i++)
        {
            float a = (float)i / segs * Mathf.PI * 2f;
            lr.SetPosition(i, center + new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f));
        }

        yield return new WaitForSecondsRealtime(1.5f);

        if (sfx != null && boomsound != null) sfx.PlayOneShot(boomsound);

        foreach (var col in Physics2D.OverlapCircleAll(center, radius))
        {
            health h = col.GetComponentInParent<health>();
            if (h != null) h.takedamage(damage);

            movement m = col.GetComponentInParent<movement>();
            if (m != null && m.rb != null)
            {
                Vector2 push = ((Vector2)m.transform.position - (Vector2)center + Vector2.up).normalized;
                m.rb.AddForce(push * knockback, ForceMode2D.Impulse);
            }
        }

        Destroy(marker);
    }
}