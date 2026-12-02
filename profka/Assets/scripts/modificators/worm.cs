using UnityEngine;
using System.Collections;

public class worm : MonoBehaviour
{
    public Transform p1;
    public Transform p2;
    public Sprite wormsprite;              
    public float cooldown = 6f;

    [Header("размер и сегменты")]
    public int segmentcount = 7;           
    public float segmentspacing = 0.045f;   
    public float flightduration = 1.15f;   

    private Sprite fallbackcircle;

    void Start()
    {
        if (wormsprite == null)
        {

            Texture2D tex = new Texture2D(32, 32);
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                    tex.SetPixel(x, y, Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) <= 15f ? Color.white : Color.clear);
            tex.Apply();
            fallbackcircle = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        }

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

        //рандомим форму и длину дуги
        float halfspan = Random.Range(6f, 11.5f);// от крутой дуги до широкого пролёта
        float depth = Random.Range(15f, 20f);// глубокий вылет из-под карты и уход вниз
        float apexabove = Random.Range(1.5f, 3.8f);// насколько выше игрока пройдёт вершина
        float skew = Random.Range(-2.5f, 2.5f);// лёгкая асимметрия входа и выхода

        Vector3 start = peak + new Vector3((-halfspan + skew) * dir, -depth, 0f);
        Vector3 end = peak + new Vector3((halfspan + skew) * dir, -depth, 0f);
        // компенсация глубины 
        Vector3 control = peak + new Vector3(skew * 0.5f * dir, depth + apexabove * 2f, 0f);

        GameObject arcObj = new GameObject("WormArc");
        LineRenderer lr = arcObj.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.sortingOrder = 14;
        lr.startWidth = 0.08f;
        lr.endWidth = 0.08f;
        lr.startColor = new Color(1f, 0.4f, 0f, 0.8f);
        lr.endColor = new Color(1f, 0.4f, 0f, 0.8f);
        lr.positionCount = 37; //плавная длинная дуга

        for (int i = 0; i <= 36; i++)
        {
            float p = i / 36f;
            lr.SetPosition(i, bezier(start, control, end, p));
        }

        yield return new WaitForSecondsRealtime(1.5f);
        Destroy(arcObj);

        // оздаём голову и сегменты тела
        Sprite spr = wormsprite != null ? wormsprite : fallbackcircle;
        GameObject[] segments = new GameObject[segmentcount];
        float[] radii = new float[segmentcount];

        for (int i = 0; i < segmentcount; i++)
        {
            GameObject seg = new GameObject("WormSeg_" + i);
            SpriteRenderer sr = seg.AddComponent<SpriteRenderer>();
            sr.sprite = spr;
            sr.sortingOrder = 12 - (i > 0 ? 1 : 0);

            float tsize = (segmentcount > 1) ? (float)i / (segmentcount - 1) : 0f;
            float scale = (i == 0) ? 1.45f : Mathf.Lerp(1.25f, 0.6f, tsize);
            seg.transform.localScale = Vector3.one * scale;
            radii[i] = scale * 0.48f;

            // голова чуть ярче, тело чередуется по оттенку
            sr.color = (i == 0)
                ? new Color(0.95f, 0.2f, 0.3f)
                : ((i % 2 == 0) ? new Color(0.8f, 0.25f, 0.35f) : new Color(0.68f, 0.2f, 0.3f));

            seg.SetActive(false);
            segments[i] = seg;
        }

        float totalspan = 1f + (segmentcount - 1) * segmentspacing;
        float elapsed = 0f;

        while (elapsed < flightduration * totalspan)
        {
            elapsed += Time.deltaTime;
            float headp = elapsed / flightduration;

            for (int i = 0; i < segmentcount; i++)
            {
                float segp = headp - i * segmentspacing;
                if (segp < 0f || segp > 1f)
                {
                    segments[i].SetActive(false);
                    continue;
                }

                segments[i].SetActive(true);
                Vector3 pos = bezier(start, control, end, segp);
                segments[i].transform.position = pos;

                // разворот сегмента по направлению движения
                Vector3 nextpos = bezier(start, control, end, Mathf.Min(1f, segp + 0.01f));
                Vector3 tangent = nextpos - pos;
                if (tangent.sqrMagnitude > 0.00001f)
                {
                    float angle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
                    segments[i].transform.rotation = Quaternion.Euler(0f, 0f, angle);
                }

                // урон от любого сегмента червяка
                foreach (var col in Physics2D.OverlapCircleAll(pos, radii[i]))
                {
                    health h = col.GetComponentInParent<health>();
                    if (h != null) h.takedamage(h.maxhealth);
                }
            }

            yield return null;
        }

        for (int i = 0; i < segmentcount; i++)
        {
            Destroy(segments[i]);
        }
    }

    Vector3 bezier(Vector3 a, Vector3 b, Vector3 c, float t)
    {
        float u = 1f - t;
        return u * u * a + 2f * u * t * b + t * t * c;
    }
}