using UnityEngine;
using TMPro;

public class roundexit : MonoBehaviour
{
    [Header("окно выхода и движение")]
    public float windowtime = 2f;      
    public Transform exitobject;         
    public Vector3 moveoffset = new Vector3(0f, 3f, 0f); 

    [Header("звук (опционально)")]
    public AudioSource sfx;
    public AudioClip exitsound;

    [Header("экран конца матча (опционально)")]
    public GameObject gameoverpanel;        // панель победителя на Canvas
    public TMP_Text winnertext;             // текст победителя
    public TMP_Text scoretext;              // счёт

    private bool triggered = false;
    private bool roundended = false;
    private bool p1in = false;
    private bool p2in = false;
    private float timer = 0f;

    private Vector3 startpos;
    private Vector3 endpos;

    void Start()
    {
        if (gameoverpanel != null) gameoverpanel.SetActive(false);

        if (exitobject != null)
        {
            startpos = exitobject.position;
            endpos = startpos + moveoffset;
        }

        updatescoreui();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (roundended) return;

        // определяем, какой именно игрок залетел, через скрипт movement
        movement m = collision.GetComponentInParent<movement>();
        if (m == null) return;

        if (m.player1 && !p1in)
        {
            p1in = true;
            m.gameObject.SetActive(false); // "запрыгнул" внутрь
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

        // первый заход — запускаем окно и звук
        if (!triggered)
        {
            triggered = true;
            timer = windowtime;

            if (sfx != null && exitsound != null)
            {
                sfx.PlayOneShot(exitsound);
            }
        }

        // если успели оба о докручиваем закрытие
        if (p1in && p2in && timer > 0.4f)
        {
            timer = 0.4f;
        }
    }

    void Update()
    {
        if (!triggered || roundended) return;

        timer -= Time.deltaTime;

        // двигаем фуру/вертолёт/люк пока идёт окно
        if (exitobject != null && windowtime > 0f)
        {
            float progress = 1f - Mathf.Clamp01(timer / windowtime);
            exitobject.position = Vector3.Lerp(startpos, endpos, progress);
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

        int win = gamemanager.getwinner();

        if (win == 0)
        {
            // матч ещё идёт через секунду грузим следующую карту
            Invoke("nextround", 1f);
        }
        else
        {
            // кто-то набрал нужное число очков
            if (gameoverpanel != null)
            {
                gameoverpanel.SetActive(true);
            }

            if (winnertext != null)
            {
                if (win == 1) winnertext.text = "Победил Игрок 1!";
                else if (win == 2) winnertext.text = "Победил Игрок 2!";
                else winnertext.text = "Ничья!";
            }
            else if (gameoverpanel == null)
            {
              
                gamemanager.p1score = 0;
                gamemanager.p2score = 0;
                Invoke("nextround", 2f);
            }
        }
    }

    void nextround()
    {
        gamemanager.loadnextmap();
    }

    void updatescoreui()
    {
        if (scoretext != null)
        {
            scoretext.text = gamemanager.p1score + " : " + gamemanager.p2score;
        }
    }
}