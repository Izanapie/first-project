using UnityEngine;
using System.Collections;

public class block : MonoBehaviour
{
    public Transform p1;
    public Transform p2;
    public Sprite blocksprite;
    public float cooldown = 5f;

    void Start()
    {
        StartCoroutine(blockloop());
    }

    IEnumerator blockloop()
    {
        yield return new WaitForSecondsRealtime(2.5f);

        while (true)
        {
            Transform target = (Random.value > 0.5f) ? p1 : p2;
            if (target != null && target.gameObject.activeInHierarchy)
            {
                yield return StartCoroutine(dropblock(target));
            }
            yield return new WaitForSecondsRealtime(cooldown);
        }
    }

    IEnumerator dropblock(Transform target)
    {
        GameObject warn = new GameObject("BlockWarn");
        LineRenderer lr = warn.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.sortingOrder = 14;
        lr.startWidth = 1.6f;
        lr.endWidth = 1.6f;
        lr.startColor = new Color(1f, 0f, 0f, 0.25f);
        lr.endColor = new Color(1f, 0f, 0f, 0.25f);
        lr.positionCount = 2;

        float x = target.position.x;
        float y = target.position.y;

        float t = 0f;
        while (t < 0.45f)
        {
            t += Time.unscaledDeltaTime;
            if (target != null) { x = target.position.x; y = target.position.y; }
            lr.SetPosition(0, new Vector3(x, y + 14f, 0f));
            lr.SetPosition(1, new Vector3(x, y - 6f, 0f));
            yield return null;
        }

        // фиксация перед падением
        yield return new WaitForSecondsRealtime(0.85f);
        Destroy(warn);

        GameObject block = new GameObject("HeavyBlock");
        block.transform.position = new Vector3(x, y + 13f, 0f);
        block.transform.localScale = new Vector3(1.8f, 1.4f, 1f);

        SpriteRenderer sr = block.AddComponent<SpriteRenderer>();
        sr.sprite = blocksprite;
        sr.color = new Color(0.35f, 0.35f, 0.4f);
        sr.sortingOrder = 11;

        float fallt = 0f;
        while (fallt < 1.3f)
        {
            fallt += Time.deltaTime;
            block.transform.position += Vector3.down * 22f * Time.deltaTime;

            foreach (var col in Physics2D.OverlapBoxAll(block.transform.position, new Vector2(1.7f, 1.3f), 0f))
            {
                health h = col.GetComponentInParent<health>();
                if (h != null) h.takedamage(h.maxhealth);
            }
            yield return null;
        }

        Destroy(block);
    }
}