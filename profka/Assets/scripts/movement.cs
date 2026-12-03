using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    [Header("игрок 1 или 2")]
    public bool player1 = true;
    [Header("физика")]
    public Rigidbody2D rb; // сюда закинуть объект 
    public SpriteRenderer sr; // спрайт тела для разворота

    [Header("наклон")]
    public float maxtiltangle = 78f; // вцелом понятно и по названиям
    public float tiltspeed = 160f;
    public float returnspeed = 2f;

    [Header("прыжок")]
    public float Force = 12f; // сила прыжка
    public float mintiltangle = 15f; // минимальный угол на который можно прыгнуть
    [Range(0f, 1f)]
    public float inertia = 0.55f; // кэф инерции
    public float friction = 0.95f; // кэф трения
    public Vector2 complace = new Vector2(0f, -1f); // complace - расположение центра массы, следовательно это меняет его положение

    [Header("проверка приземления")]
    public Transform groundCheck;
    public float checkRadius = 0.25f; // радиус круга который проверяет приземление
    public LayerMask groundLayer; // землёй считаются объекты слоя ground

    private bool grounded; // на земле или нет
    private float curangle = 0f; // тек. угол
    private int prevaimdirection = 0;    // предыдущее направление прыжка 1 = влево -1 = вправо 
    [HideInInspector] public int lookdir = 1;
    [HideInInspector] public bool inverted = false;
    private bool jumpt = false; // прыгнул или нет
    private bool holding = false; // удержание кнопки или нет

    void Start()
    {
        rb.centerOfMass = complace; // подвязывание рб центра массы к тому центру массы
        if (sr == null) sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        bool inv = modifiermanager.invertcontrols;
        var leftKey = player1
            ? (inv ? Keyboard.current.dKey : Keyboard.current.aKey)
            : (inv ? Keyboard.current.rightArrowKey : Keyboard.current.leftArrowKey);
        var rightKey = player1
            ? (inv ? Keyboard.current.aKey : Keyboard.current.dKey)
            : (inv ? Keyboard.current.leftArrowKey : Keyboard.current.rightArrowKey);

        bool holdLeft = leftKey.isPressed;   
        bool holdRight = rightKey.isPressed; 
        holding = false;

        if (holdLeft && !holdRight)
        {
            holding = true;
            prevaimdirection = 1;
            lookdir = -1;
            if (sr != null) sr.flipX = true;
            curangle = Mathf.MoveTowards(curangle, maxtiltangle, tiltspeed * Time.deltaTime);
        }
        else if (holdRight && !holdLeft)
        {
            holding = true;
            prevaimdirection = -1;
            lookdir = 1;
            if (sr != null) sr.flipX = false;
            curangle = Mathf.MoveTowards(curangle, -maxtiltangle, tiltspeed * Time.deltaTime);
        }

        if (!holding)
        {
            curangle = Mathf.MoveTowards(curangle, 0f, returnspeed * Time.deltaTime);
        }


        if (grounded)
        {
            if ((leftKey.wasReleasedThisFrame && prevaimdirection == 1) ||
                (rightKey.wasReleasedThisFrame && prevaimdirection == -1)) 
            {
                jumpt = true; 
            }
        }
    }

    void FixedUpdate()
    {
        grounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer); // при приземлении

        rb.MoveRotation(curangle);
        rb.angularVelocity = 0f;

        if (grounded && !jumpt && !holding)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * friction, rb.linearVelocity.y); // гасить скорость
        }

        if (jumpt)
        {
            Jump();
            jumpt = false;
        }
    }

    void Jump()
    {

        float jumpingangle = curangle; // угол прыжка будет равен текущему углу, ставим значение как mintiltangle для прыжка в зависимости от направления(похоже что переделаю)
        if (prevaimdirection == 1 && jumpingangle < mintiltangle)
        {
            jumpingangle = mintiltangle;
        }
        else if (prevaimdirection == -1 && jumpingangle > -mintiltangle)
        {
            jumpingangle = -mintiltangle;
        }
        Vector2 jumpDir = Quaternion.Euler(0f, 0f, jumpingangle) * Vector2.up; // непосредственно прыжок
        float curvelx = rb.linearVelocity.x;
        bool samedir = (jumpDir.x * curvelx) > 0f;
        float keptvelx = samedir ? curvelx * inertia : curvelx * 0.15f;

        rb.linearVelocity = new Vector2(keptvelx, 0f);
        rb.AddForce(jumpDir * Force, ForceMode2D.Impulse);
    }
}