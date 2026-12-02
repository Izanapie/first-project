using UnityEngine;
using System.Collections;

public class worm : MonoBehaviour
{
    public Transform p1;
    public Transform p2;
    public Sprite wormsprite; 
    public float cooldown = 6f;

    void Start()
    {
        StartCoroutine(wormloop());
    }

    IEnumerator wormloop()
    {
        yield return new WaitForSecondsRealtime(3f);

        while (true)
        {
            Transform t = (Random.value > 0.5f) ? p1 : p2;
            if (t != null && t.gameObject.activeInHierarchy)
            {
                yield return StartCoroutine(launchworm(t.position));
            }
            yield return new WaitForSecondsRealtime(cooldown);
        }
    }

    IEnumerator launchworm(Vector3 peak)
    {
        float dir = Random.value > 0.5f ? 1f : -1f;
        Vector3 start = peak + new Vector3(-4.5f * dir, -6f, 0f);
        Vector3 end = peak + new Vector3(4.5f * dir, -6f, 0f);
        Vector3 control = peak + Vector3.up * 4.5f;

        GameObject arcObj = new GameObject("WormArc");
        LineRenderer lr = arcObj.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.sortingOrder = 14;
        lr.startWidth = 0.08f;
        lr.endWidth = 0.08f;
        lr.startColor = new Color(1f, 0.4f, 0f, 0.8f);
        lr.endColor = new Color(1f, 0.4f, 0f, 0.8f);
        lr.positionCount = 21;

        for (int i = 0; i <= 20; i++)
        {
            float p = i / 20f;
            lr.SetPosition(i, bezier(start, control, end, p));
        }

        yield return new WaitForSecondsRealtime(1.5f);
        Destroy(arcObj);

        GameObject head = new GameObject("WormHead");
        SpriteRenderer sr = head.AddComponent<SpriteRenderer>();
        sr.sprite = wormsprite;
        sr.color = new Color(0.85f, 0.25f, 0.35f);
        sr.sortingOrder = 12;
        head.transform.localScale = Vector3.one * 1.3f;

        float flight = 0f;
        while (flight < 0.85f)
        {
            flight += Time.deltaTime;
            float p = Mathf.Clamp01(flight / 0.85f);
            head.transform.position = bezier(start, control, end, p);

            foreach (var col in Physics2D.OverlapCircleAll(head.transform.position, 0.65f))
            {
                health h = col.GetComponentInParent<health>();
                if (h != null) h.takedamage(h.maxhealth);
            }
            yield return null;
        }

        Destroy(head);
    }

    Vector3 bezier(Vector3 a, Vector3 b, Vector3 c, float t)
    {
        float u = 1f - t;
        return u * u * a + 2f * u * t * b + t * t * c;
    }
}