using UnityEngine;
using System.Collections;

public class staribog : MonoBehaviour
{
    public Transform p1;
    public Transform p2;
    public LayerMask groundlayer;

    [Header("тайминги и размеры")]
    public float cooldown = 6f;
    public float laserspacing = 0.85f; // расстояние между лазерами
    public float lightningradius = 1.3f;

    [Header("визуал и звук")]
    public AudioSource sfx;
    public AudioClip[] voicelines; // пул фраз Старого Бога
    public AudioClip lasersound;
    public AudioClip lightningsound;

    private LineRenderer line1;
    private LineRenderer line2;

    void Start()
    {
        line1 = createline("GodLine1");
        line2 = createline("GodLine2");
        StartCoroutine(attackloop());
    }

    LineRenderer createline(string objname)
    {
        GameObject go = new GameObject(objname);
        go.transform.SetParent(transform);
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.sortingOrder = 15;
        lr.enabled = false;
        return lr;
    }

    IEnumerator attackloop()
    {
        yield return new WaitForSecondsRealtime(2.5f);

        while (true)
        {
            Transform target = picktarget();
            if (target != null)
            {
                if (sfx != null && voicelines != null && voicelines.Length > 0)
                    sfx.PlayOneShot(voicelines[Random.Range(0, voicelines.Length)]);

                if (Random.value > 0.5f)
                    yield return StartCoroutine(doublelaser(target));
                else
                    yield return StartCoroutine(lightningstrike(target));
            }

            yield return new WaitForSecondsRealtime(cooldown);
        }
    }

    Transform picktarget()
    {
        health h1 = p1 != null ? p1.GetComponent<health>() : null;
        health h2 = p2 != null ? p2.GetComponent<health>() : null;
        bool a1 = h1 != null && !h1.dead && p1.gameObject.activeInHierarchy;
        bool a2 = h2 != null && !h2.dead && p2.gameObject.activeInHierarchy;

        if (a1 && a2) return Random.value > 0.5f ? p1 : p2;
        if (a1) return p1;
        if (a2) return p2;
        return null;
    }

    IEnumerator doublelaser(Transform target)
    {
        float x = target.position.x;
        float top = target.position.y + 18f;
        float bot = target.position.y - 18f;

        // 0.6 сек ведём прицел за игроком
        float t = 0f;
        while (t < 0.6f)
        {
            t += Time.unscaledDeltaTime;
            if (target != null)
            {
                x = target.position.x;
                top = target.position.y + 18f;
                bot = target.position.y - 18f;
            }
            setbeam(line1, x - laserspacing * 0.5f, top, bot, 0.06f, new Color(1f, 0.2f, 0.2f, 0.7f));
            setbeam(line2, x + laserspacing * 0.5f, top, bot, 0.06f, new Color(1f, 0.2f, 0.2f, 0.7f));
            yield return null;
        }

        // 0.75 сек фиксация перед выстрелом
        yield return new WaitForSecondsRealtime(0.75f);

        if (sfx != null && lasersound != null) sfx.PlayOneShot(lasersound);

        float leftx = x - laserspacing * 0.5f;
        float rightx = x + laserspacing * 0.5f;

        setbeam(line1, leftx, top, bot, 0.42f, Color.cyan);
        setbeam(line2, rightx, top, bot, 0.42f, Color.cyan);

        killinbox(new Vector2(leftx, (top + bot) * 0.5f), new Vector2(0.35f, 36f));
        killinbox(new Vector2(rightx, (top + bot) * 0.5f), new Vector2(0.35f, 36f));

        yield return new WaitForSecondsRealtime(0.35f);

        line1.enabled = false;
        line2.enabled = false;
    }

    IEnumerator lightningstrike(Transform target)
    {
        Vector3 strike = target.position;
        RaycastHit2D hit = Physics2D.Raycast(target.position + Vector3.up * 2f, Vector2.down, 25f, groundlayer);
        if (hit.collider != null) strike = hit.point;

        float skyy = strike.y + 16f;

        // предупреждение на месте удара
        line1.enabled = true;
        line1.positionCount = 2;
        line1.startWidth = 0.08f;
        line1.endWidth = 0.08f;
        line1.startColor = Color.yellow;
        line1.endColor = Color.yellow;
        line1.SetPosition(0, new Vector3(strike.x, skyy, 0f));
        line1.SetPosition(1, strike);

        yield return new WaitForSecondsRealtime(1.15f);

        if (sfx != null && lightningsound != null) sfx.PlayOneShot(lightningsound);

        // ломаная молния
        int segs = 7;
        line1.positionCount = segs;
        line1.startWidth = 0.55f;
        line1.endWidth = 0.35f;
        line1.startColor = Color.white;
        line1.endColor = new Color(0.5f, 0.85f, 1f, 1f);

        for (int i = 0; i < segs; i++)
        {
            float p = (float)i / (segs - 1);
            float jx = (i == 0 || i == segs - 1) ? 0f : Random.Range(-0.7f, 0.7f);
            line1.SetPosition(i, new Vector3(strike.x + jx, Mathf.Lerp(skyy, strike.y, p), 0f));
        }

        foreach (var col in Physics2D.OverlapCircleAll(strike, lightningradius))
        {
            health h = col.GetComponentInParent<health>();
            if (h != null) h.takedamage(h.maxhealth);
        }

        yield return new WaitForSecondsRealtime(0.28f);

        line1.enabled = false;
    }

    void setbeam(LineRenderer lr, float x, float top, float bot, float w, Color c)
    {
        lr.enabled = true;
        lr.positionCount = 2;
        lr.startWidth = w;
        lr.endWidth = w;
        lr.startColor = c;
        lr.endColor = c;
        lr.SetPosition(0, new Vector3(x, top, 0f));
        lr.SetPosition(1, new Vector3(x, bot, 0f));
    }

    void killinbox(Vector2 center, Vector2 size)
    {
        foreach (var col in Physics2D.OverlapBoxAll(center, size, 0f))
        {
            health h = col.GetComponentInParent<health>();
            if (h != null) h.takedamage(h.maxhealth);
        }
    }
}