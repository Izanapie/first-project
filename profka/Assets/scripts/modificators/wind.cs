using UnityEngine;

public class wind : MonoBehaviour
{
    public movement p1;
    public movement p2;
    public float windforce = 14f;

    private float dir = 1f;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 5f)
        {
            timer = 0f;
            dir = (Random.value > 0.5f) ? 1f : -1f;
        }
    }

    void FixedUpdate()
    {
        if (p1 != null && p1.rb != null) p1.rb.AddForce(Vector2.right * dir * windforce);
        if (p2 != null && p2.rb != null) p2.rb.AddForce(Vector2.right * dir * windforce);
    }
}