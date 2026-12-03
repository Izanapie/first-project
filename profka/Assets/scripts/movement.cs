using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    [Header("игрок и ссылки")]
    public bool player1 = true;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Transform groundcheck;
    public float groundradius = 0.2f;
    public LayerMask groundlayer;

    [Header("физика и прыжок")]
    public float jumpforce = 11f;
    public float sidejumpforce = 6.5f;
    public float inertia = 0.915f;
    public float friction = 0.98f;
    public float maxtiltangle = 35f;
    public float tiltspeed = 180f;

    [HideInInspector] public int lookdir = 1;// 1 = вправо, -1 = влево (для пушки без цели)
    [HideInInspector] public bool inverted = false; // для мода "Пьяное управление"

    private bool grounded;
    private bool isholding;
    private float curangle = 0f;
    private int prevaimdirection = 0; // 1 = влево, -1 = вправо

    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (sr == null) sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // проверка земли
        Vector2 checkpos = groundcheck != null
            ? (Vector2)groundcheck.position
            : (Vector2)transform.position + Vector2.down * 0.5f;
        grounded = Physics2D.OverlapCircle(checkpos, groundradius, groundlayer);

        // подмена самих клавиш при "Пьяном управлении"
        var leftKey = player1
            ? (inverted ? Keyboard.current.dKey : Keyboard.current.aKey)
            : (inverted ? Keyboard.current.rightArrowKey : Keyboard.current.leftArrowKey);

        var rightKey = player1
            ? (inverted ? Keyboard.current.aKey : Keyboard.current.dKey)
            : (inverted ? Keyboard.current.leftArrowKey : Keyboard.current.rightArrowKey);

        bool holdLeft = leftKey.isPressed;
        bool holdRight = rightKey.isPressed;
        isholding = false;

        if (holdLeft && !holdRight)
        {
            isholding = true;
            prevaimdirection = 1;
            lookdir = -1;
            if (sr != null) sr.flipX = true;
            curangle = Mathf.MoveTowards(curangle, maxtiltangle, tiltspeed * Time.deltaTime);
        }
        else if (holdRight && !holdLeft)
        {
            isholding = true;
            prevaimdirection = -1;
            lookdir = 1;
            if (sr != null) sr.flipX = false;
            curangle = Mathf.MoveTowards(curangle, -maxtiltangle, tiltspeed * Time.deltaTime);
        }
        else
        {
            curangle = Mathf.MoveTowards(curangle, 0f, tiltspeed * 1.5f * Time.deltaTime);
        }

        transform.rotation = Quaternion.Euler(0f, 0f, curangle);

        // прыжок при отпускании кнопки на земле
        bool released = (leftKey.wasReleasedThisFrame && !holdRight) ||
                        (rightKey.wasReleasedThisFrame && !holdLeft);

        if (grounded && released && prevaimdirection != 0)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        if (grounded && !isholding)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * friction, rb.linearVelocity.y);
        }
    }

    void Jump()
    {
        if (rb == null) return;

        float keptvelx = rb.linearVelocity.x * inertia;
        float jumpdir = -prevaimdirection; 

        rb.linearVelocity = new Vector2(keptvelx + jumpdir * sidejumpforce, jumpforce);

        curangle = 0f;
        transform.rotation = Quaternion.identity;
    }
}