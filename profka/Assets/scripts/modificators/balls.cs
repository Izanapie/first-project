using UnityEngine;

public class balls : MonoBehaviour
{
    public Transform p1;
    public Transform p2;
    public Sprite ballsprite;           // стандартный Circle
    public float spawninterval = 0.85f;

    private float timer = 0f;
    private PhysicsMaterial2D bouncemat;

    void Start()
    {
        bouncemat = new PhysicsMaterial2D("BallBounce");
        bouncemat.bounciness = 0.85f;
        bouncemat.friction = 0.1f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < spawninterval) return;
        timer = 0f;

        Transform refplayer = (Random.value > 0.5f) ? p1 : p2;
        if (refplayer == null) return;

        Vector3 pos = refplayer.position + new Vector3(Random.Range(-9f, 9f), 11f, 0f);

        GameObject ball = new GameObject("FallingBall");
        ball.transform.position = pos;
        ball.transform.localScale = Vector3.one * Random.Range(0.7f, 1.2f);

        SpriteRenderer sr = ball.AddComponent<SpriteRenderer>();
        sr.sprite = ballsprite;
        sr.color = Random.ColorHSV(0f, 1f, 0.7f, 1f, 0.8f, 1f);
        sr.sortingOrder = 5;

        Rigidbody2D rb = ball.AddComponent<Rigidbody2D>();
        rb.mass = 0.45f;
        rb.gravityScale = 1.6f;

        CircleCollider2D col = ball.AddComponent<CircleCollider2D>();
        col.sharedMaterial = bouncemat;

        Destroy(ball, 6f);
    }
}