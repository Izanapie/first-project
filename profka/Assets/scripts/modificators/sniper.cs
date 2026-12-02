using UnityEngine;
using System.Collections;

public class sniper : MonoBehaviour
{
    public Transform p1;
    public Transform p2;
    public LayerMask groundlayer;

    public float cooldown = 5.5f;
    public AudioSource sfx;
    public AudioClip shotsound;

    private LineRenderer sightline;

    void Start()
    {
        GameObject go = new GameObject("SniperSight");
        go.transform.SetParent(transform);
        sightline = go.AddComponent<LineRenderer>();
        sightline.material = new Material(Shader.Find("Sprites/Default"));
        sightline.sortingOrder = 15;
        sightline.positionCount = 2;
        sightline.enabled = false;

        StartCoroutine(sniperloop());
    }

    IEnumerator sniperloop()
    {
        yield return new WaitForSecondsRealtime(2f);

        while (true)
        {
            Transform target = picktarget();
            if (target != null)
            {
                yield return StartCoroutine(aimandshoot(target));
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

    IEnumerator aimandshoot(Transform target)
    {
        float sidex = (Random.value > 0.5f ? 1f : -1f) * Random.Range(7f, 12f);
        Vector3 origin = target.position + new Vector3(sidex, 11f, 0f);
        Vector2 dir = (target.position - origin).normalized;

        sightline.enabled = true;
        sightline.startWidth = 0.05f;
        sightline.endWidth = 0.05f;
        sightline.startColor = new Color(1f, 0f, 0f, 0.75f);
        sightline.endColor = new Color(1f, 0f, 0f, 0.75f);

        // 1.1 сек ведём прицел за целью
        float t = 0f;
        while (t < 1.1f)
        {
            t += Time.unscaledDeltaTime;
            if (target != null) dir = (target.position - origin).normalized;
            updatelaser(origin, dir);
            yield return null;
        }

        // 0.65 сек фиксация перед выстрелом
        sightline.startWidth = 0.09f;
        sightline.endWidth = 0.09f;
        float lockt = 0f;
        while (lockt < 0.65f)
        {
            lockt += Time.unscaledDeltaTime;
            updatelaser(origin, dir);
            yield return null;
        }

        // выстрел: пуля ломается об первый коллайдер Ground
        if (sfx != null && shotsound != null) sfx.PlayOneShot(shotsound);

        float dist = getclippeddist(origin, dir);
        Vector3 endpoint = origin + (Vector3)(dir * dist);

        sightline.startWidth = 0.28f;
        sightline.endWidth = 0.28f;
        sightline.startColor = Color.yellow;
        sightline.endColor = Color.white;
        sightline.SetPosition(0, origin);
        sightline.SetPosition(1, endpoint);

        foreach (var hit in Physics2D.CircleCastAll(origin, 0.25f, dir, dist))
        {
            health h = hit.collider.GetComponentInParent<health>();
            if (h != null) h.takedamage(h.maxhealth);
        }

        yield return new WaitForSecondsRealtime(0.16f);
        sightline.enabled = false;
    }

    float getclippeddist(Vector3 origin, Vector2 dir)
    {
        RaycastHit2D wall = Physics2D.Raycast(origin, dir, 40f, groundlayer);
        return wall.collider != null ? wall.distance : 40f;
    }

    void updatelaser(Vector3 origin, Vector2 dir)
    {
        float dist = getclippeddist(origin, dir);
        sightline.SetPosition(0, origin);
        sightline.SetPosition(1, origin + (Vector3)(dir * dist));
    }
}