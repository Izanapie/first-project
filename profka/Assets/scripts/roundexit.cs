using UnityEngine;
using TMPro;

public class roundexit : MonoBehaviour
{
    [Header("окно выхода и движение")]
    public float windowtime = 1.5f;
    public Transform exitobject;
    public Vector3 moveoffset = new Vector3(0f, 3f, 0f);
    public float rotateoffset = 0f;
    public bool easein = true;

    [Header("звук ")]
    public AudioSource sfx;
    public AudioClip exitsound;

    [Header("UI")]
    public TMP_Text scoretext;
    public TMP_Text winnertext;
    public GameObject gameoverpanel;

    private bool triggered = false;
    private bool roundended = false;
    private bool p1in = false;
    private bool p2in = false;
    private float timer = 0f;

    private Vector3 startpos;
    private Vector3 endpos;
    private Quaternion startrot;
    private Quaternion endrot;

    void Start()
    {
        foreach (TMP_Text t in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include))
        {
            if (scoretext == null && t.gameObject.name == "ScoreText") scoretext = t;
            if (winnertext == null && t.gameObject.name == "WinnerText") winnertext = t;
        }

        if (winnertext != null) winnertext.gameObject.SetActive(false);
        if (gameoverpanel != null) gameoverpanel.SetActive(false);

        if (exitobject != null)
        {
            startpos = exitobject.position;
            endpos = startpos + moveoffset;
            startrot = exitobject.rotation;
            endrot = startrot * Quaternion.Euler(0f, 0f, rotateoffset);
        }

        updatescoreui();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (roundended) return;

        movement m = collision.GetComponentInParent<movement>();
        if (m == null) return;

        if (m.player1 && !p1in)
        {
            p1in = true;
            m.gameObject.SetActive(false);
        }
        else if (!m.player1 && !p2in)
        {
            p2in = true;
            m.gameObject.SetActive(false);
        }
        else
        {
            return;
        }

        // Первый зашёл в финиш запускаем таймер и рисуем ПОБЕДА на его половине экрана
        if (!triggered)
        {
            triggered = true;
            timer = windowtime;
            showvictory(m.player1 ? 1 : 2, "ПОБЕДА!");

            if (sfx != null && exitsound != null)
            {
                sfx.PlayOneShot(exitsound);
            }
        }

        // Если второй тоже успел запрыгнуть — пишем по центру и ускоряем отлёт
        if (p1in && p2in)
        {
            showvictory(3, "ОБА УСПЕЛИ!");
            if (timer > 0.4f) timer = 0.4f;
        }
    }

    void Update()
    {
        if (!triggered || roundended) return;

        float speed = (p1in && p2in) ? 2.5f : 1f;
        timer -= Time.deltaTime * speed;

        if (exitobject != null && windowtime > 0f)
        {
            float progress = 1f - Mathf.Clamp01(timer / windowtime);
            float t = easein ? progress * progress : progress;
            exitobject.position = Vector3.Lerp(startpos, endpos, t);
            exitobject.rotation = Quaternion.Lerp(startrot, endrot, t);
        }

        if (timer <= 0f)
        {
            finishround();
        }
    }

    void finishround()
    {
        roundended = true;
        gamemanager.addpoints(p1in, p2in);
        updatescoreui();

        if (p1in && !p2in) gamemanager.lastloser = 2;
        else if (p2in && !p1in) gamemanager.lastloser = 1;
        else gamemanager.lastloser = 0;

        int win = gamemanager.getwinner();

        if (win == 0)
        {
            Invoke("nextround", 1f);
        }
        else
        {
            showvictory(win, win == 3 ? "НИЧЬЯ!" : "ПОБЕДА В МАТЧЕ!");

            if (gameoverpanel != null)
            {
                gameoverpanel.SetActive(true);
            }
            else
            {
                gamemanager.p1score = 0;
                gamemanager.p2score = 0;
                Invoke("nextround", 2.5f);
            }
        }
    }

    // Ставит надпись точечным якорем ровно в середину половины экрана победителя
    void showvictory(int player, string label)
    {
        if (winnertext == null) return;

        RectTransform rt = winnertext.rectTransform;
        Vector2 centeranchor = new Vector2(0.5f, 0.5f);

        if (player == 1)
        {
            // Игрок 1: верх экрана (если горизонтальный сплит) или левая половина (если вертикальный)
            centeranchor = splitscreen.horizontal ? new Vector2(0.5f, 0.75f) : new Vector2(0.25f, 0.5f);
        }
        else if (player == 2)
        {
            // Игрок 2: низ экрана (если горизонтальный сплит) или правая половина (если вертикальный)
            centeranchor = splitscreen.horizontal ? new Vector2(0.5f, 0.25f) : new Vector2(0.75f, 0.5f);
        }

        rt.anchorMin = centeranchor;
        rt.anchorMax = centeranchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;

        winnertext.text = label;
        winnertext.gameObject.SetActive(true);
    }

    void nextround()
    {
        gamemanager.loadnextmap();
    }

    void updatescoreui()
    {
        if (scoretext != null)
        {
            scoretext.text = "Игрок 1: " + gamemanager.p1score + "  Игрок 2: " + gamemanager.p2score;
        }
    }
}