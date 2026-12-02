using UnityEngine;
using UnityEngine.SceneManagement;

public class gamemanager : MonoBehaviour
{
    // стасик чтобы не сбрасывало
    public static int p1score = 0;
    public static int p2score = 0;
    public static int lastloser = 0;
    public static int targetscore = 3; // до скольки очков играем
    public static int moddifficulty = 0; // сложность модов

    public static string[] savedmaps;
    public static string lastmap = "";
    public static string savedmenu = "MainMenu";

    [Header("список карт (точные названия сцен)")]
    public string[] mapnames;               
    public string menuscene = "MainMenu";

    void Awake()
    {
        // запоминаем список карт один раз, чтобы работал в любой сцене
        if (mapnames != null && mapnames.Length > 0)
        {
            savedmaps = mapnames;
        }

        if (!string.IsNullOrEmpty(menuscene))
        {
            savedmenu = menuscene;
        }
    }

    public static void addpoints(bool p1got, bool p2got)
    {
        if (p1got) p1score++;
        if (p2got) p2score++;
    }

    // 0 = играем дальше, 1 = победил p1, 2 = победил p2, 3 = ничья
    public static int getwinner()
    {
        bool p1win = p1score >= targetscore;
        bool p2win = p2score >= targetscore;

        if (p1win && p2win)
        {
            if (p1score > p2score) return 1;
            if (p2score > p1score) return 2;
            return 3; // оба добрали до лимита в одном окне
        }

        if (p1win) return 1;
        if (p2win) return 2;
        return 0;
    }

    public static void loadnextmap()
    {
        Time.timeScale = 1f;

        // если список карт пустой просто перезапускаем текущую сцену 
        if (savedmaps == null || savedmaps.Length == 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        if (savedmaps.Length == 1)
        {
            SceneManager.LoadScene(savedmaps[0]);
            return;
        }

        // выбираем случайную карту, но не ту же самую, что была только что
        string next = lastmap;
        int tries = 0;
        while (next == lastmap && tries < 10)
        {
            next = savedmaps[Random.Range(0, savedmaps.Length)];
            tries++;
        }

        lastmap = next;
        SceneManager.LoadScene(next);
    }


    public void startmatch()
    {
        p1score = 0;
        p2score = 0;
        lastloser = 0;
        lastmap = "";
        loadnextmap();
    }

    public void backtomenu()
    {
        p1score = 0;
        p2score = 0;
        lastloser = 0;
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        SceneManager.LoadScene(savedmenu);
    }
}