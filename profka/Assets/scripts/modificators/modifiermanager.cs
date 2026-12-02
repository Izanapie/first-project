using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class modifiermanager : MonoBehaviour
{
    [Header("игроки и камеры")]
    public movement p1move;
    public movement p2move;
    public Camera cam1;
    public Camera cam2;

    [Header("текст активных модов на HUD")]
    public TMP_Text modlisttext;

    [Header("настройки простых модов")]
    public GameObject rainparticles;// система частиц дождя (выкл по умолчанию)
    public GameObject darknessoverlay;      // чёрный квадрат Visible Outside Mask (выкл по умолчанию)
    public GameObject p1darkmask;           // SpriteMask на P1 (выкл по умолчанию)
    public GameObject p2darkmask;           // SpriteMask на P2 (выкл по умолчанию)
    public WeaponData brickweapon;          // карточка кирпича для мода "Догони меня кирпич"

    [Header("объекты угроз и событий (выкл по умолчанию)")]
    public GameObject fallingballsObj;
    public GameObject bombardmentObj;
    public GameObject wormObj;
    public GameObject fallingblockObj;
    public GameObject swapObj;
    public GameObject windObj;
    public GameObject staribogObj;
    public GameObject sniperObj;

    private bool lavamode = false;
    private float p1groundtimer = 0f;
    private float p2groundtimer = 0f;

    private health h1;
    private health h2;

    // 0:Дождь, 1:Луна, 2:Мячики, 3:x2 Скорость, 4:Тьма, 5:Зазеркалье,
    // 6:Бомбардировка, 7:Червяк, 8:Блок, 9:Свап, 10:Пол-лава, 11:Ветер,
    // 12:Ваншот, 13:Отдача, 14:Кирпичи, 15:Без аима, 16:Пьяное упр, 17:Старый Бог, 18:Снайпер
    private readonly string[] allnames = new string[]
    {
        "Дождь",
        "Лунная гравитация",
        "Падающие мячики",
        "x2 скорость всего",
        "Проклятье тьмы",
        "Зазеркалье",
        "Бомбардировка",
        "Червяк-убийца",
        "Падающий блок",
        "Свап",
        "Пол — это лава",
        "Ураганный ветер",
        "Ваншот (1 HP)",
        "Бешеная отдача",
        "Догони меня кирпич",
        "Без автоаима",
        "Пьяное управление",
        "Старый Бог",
        "Снайпер"
    };

    void Awake()
    {
        // гарантированный сброс времени от предыдущего раунда
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }

    void Start()
    {
        if (p1move != null) h1 = p1move.GetComponent<health>();
        if (p2move != null) h2 = p2move.GetComponent<health>();

        int diff = gamemanager.moddifficulty;
        if (diff <= 0)
        {
            if (modlisttext != null) modlisttext.text = "";
            return;
        }

        int count = 1;
        if (diff == 2) count = Random.Range(2, 4);// 2-3
        else if (diff >= 3) count = Random.Range(3, 6);// 3-5

        int maxhazards = (diff == 2) ? 1 : (diff >= 3 ? 2 : 1);

        List<int> chosen = pickmodifiers(count, maxhazards);
        List<string> labels = new List<string>();

        for (int i = 0; i < chosen.Count; i++)
        {
            applymodifier(chosen[i]);
            labels.Add("• " + allnames[chosen[i]]);
        }

        if (modlisttext != null)
        {
            modlisttext.text = string.Join("\n", labels);
        }
    }

    List<int> pickmodifiers(int count, int maxhazards)
    {
        List<int> pool = new List<int>();
        for (int i = 0; i < allnames.Length; i++) pool.Add(i);

        List<int> result = new List<int>();
        int hazardcount = 0;

        while (result.Count < count && pool.Count > 0)
        {
            int idx = Random.Range(0, pool.Count);
            int id = pool[idx];
            pool.RemoveAt(idx);

            // исключаем конфликтующие пары
            if (id == 14 && result.Contains(15)) continue; // кирпич + без аима
            if (id == 15 && result.Contains(14)) continue;
            if (id == 5 && result.Contains(16)) continue;  // зазеркалье + пьяное управление
            if (id == 16 && result.Contains(5)) continue;

            // лимит на тяжёлые экранные угрозы
            bool ishazard = (id == 2 || id == 6 || id == 7 || id == 8 || id == 17 || id == 18);
            if (ishazard)
            {
                if (hazardcount >= maxhazards) continue;
                hazardcount++;
            }

            result.Add(id);
        }

        return result;
    }

    void applymodifier(int id)
    {
        switch (id)
        {
            case 0: // Дождь
                if (p1move != null) p1move.friction = 0.998f;
                if (p2move != null) p2move.friction = 0.998f;
                if (rainparticles != null) rainparticles.SetActive(true);
                break;

            case 1: // Лунная гравитация
                setgravity(p1move, 0.95f);
                setgravity(p2move, 0.95f);
                break;

            case 2: // Падающие мячики
                if (fallingballsObj != null) fallingballsObj.SetActive(true);
                break;

            case 3: // x2 скорость всего
                Time.timeScale = 1.5f;
                Time.fixedDeltaTime = 0.02f * Time.timeScale;
                break;

            case 4: // Проклятье тьмы
                if (darknessoverlay != null) darknessoverlay.SetActive(true);
                if (p1darkmask != null) p1darkmask.SetActive(true);
                if (p2darkmask != null) p2darkmask.SetActive(true);
                break;

            case 5: // Зазеркалье (только визуал камер)
                mirrorcam(cam1);
                mirrorcam(cam2);
                break;

            case 6: // Бомбардировка
                if (bombardmentObj != null) bombardmentObj.SetActive(true);
                break;

            case 7: // Червяк-убийца
                if (wormObj != null) wormObj.SetActive(true);
                break;

            case 8: // Падающий блок
                if (fallingblockObj != null) fallingblockObj.SetActive(true);
                break;

            case 9: // Свап
                if (swapObj != null) swapObj.SetActive(true);
                break;

            case 10: // Пол — это лава
                lavamode = true;
                break;

            case 11: // Ураганный ветер
                if (windObj != null) windObj.SetActive(true);
                break;

            case 12: // Ваншот (1 HP)
                if (h1 != null) { h1.oneshot = true; h1.maxhealth = 1; }
                if (h2 != null) { h2.oneshot = true; h2.maxhealth = 1; }
                break;

            case 13: // Бешеная отдача
                foreach (var g in FindObjectsByType<gunscript>()) 
                    g.recoilmult = 2.8f;
                break;

            case 14: // Догони меня кирпич
                if (brickweapon != null && brickweapon.gunsprite != null)
                {
                    foreach (var sp in FindObjectsByType<weaponspawner>()) 
                        sp.weapons = new WeaponData[] { brickweapon };
                }
                break;

            case 15: // Без автоаима
                foreach (var g in FindObjectsByType<gunscript>()) 
                    g.aimrange = 0f;
                break;

            case 16: // Пьяное управление
                if (p1move != null) p1move.inverted = true;
                if (p2move != null) p2move.inverted = true;
                break;

            case 17: // Старый Бог
                if (staribogObj != null) staribogObj.SetActive(true);
                break;

            case 18: // Снайпер
                if (sniperObj != null) sniperObj.SetActive(true);
                break;
        }
    }

    void setgravity(movement m, float grav)
    {
        if (m == null) return;
        foreach (var rb in m.GetComponentsInChildren<Rigidbody2D>())
            rb.gravityScale = grav;
    }

    void mirrorcam(Camera c)
    {
        if (c == null) return;
        c.ResetProjectionMatrix();
        c.projectionMatrix *= Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
    }

    void Update()
    {
        if (!lavamode) return;

        checklava(p1move, h1, ref p1groundtimer);
        checklava(p2move, h2, ref p2groundtimer);
    }

    void checklava(movement m, health h, ref float timer)
    {
        if (m == null || h == null || h.dead)
        {
            timer = 0f;
            return;
        }

        // проверка касания земли 
        bool onground = Physics2D.OverlapCircle(m.transform.position + Vector3.down * 0.55f, 0.25f, LayerMask.GetMask("Ground"));
        if (onground)
        {
            timer += Time.deltaTime;
            if (timer >= 1.2f)
            {
                timer = 0f;
                h.takedamage(h.maxhealth);
            }
        }
        else
        {
            timer = 0f;
        }
    }
}