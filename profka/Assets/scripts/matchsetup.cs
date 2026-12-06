using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class SkinData
{
    public string skinname = "default";
    public Sprite bodysprite;
    public Sprite armsprite;
}

public class matchsetup : MonoBehaviour
{
    public static SkinData p1skin;
    public static SkinData p2skin;

    private static int p1index = 0;
    private static int p2index = 1;

    [Header("список скинов")]
    public SkinData[] skins;

    [Header("предпросмотр 1 игрока")]
    public Image p1bodypreview;
    public Image p1armpreview;
    public TMP_Text p1nametext;//название скина P1

    [Header("предпросмотр 2 игрока")]
    public Image p2bodypreview;
    public Image p2armpreview;
    public TMP_Text p2nametext;//  название скина P2

    [Header("тексты настроек матча")]
    public TMP_Text roundstext;// сколько очков для победы
    public TMP_Text modtext;  // сложность модификаторов

    private string[] modnames = new string[]
    {
        "Без модификаторов",
        "Лёгкий (1 мод)",
        "Средний (2-3 мода)",
        "Тяжёлый (3-5 модов)"
    };

    void Awake()
    {
        updateskins();
        updateroundsui();
        updatemodui();
    }

    // --- кнопки скинов ---

    public void nextp1()
    {
        if (skins == null || skins.Length == 0) return;
        p1index = (p1index + 1) % skins.Length;
        updateskins();
    }

    public void prevp1()
    {
        if (skins == null || skins.Length == 0) return;
        p1index = (p1index - 1 + skins.Length) % skins.Length;
        updateskins();
    }

    public void nextp2()
    {
        if (skins == null || skins.Length == 0) return;
        p2index = (p2index + 1) % skins.Length;
        updateskins();
    }

    public void prevp2()
    {
        if (skins == null || skins.Length == 0) return;
        p2index = (p2index - 1 + skins.Length) % skins.Length;
        updateskins();
    }

    // --- кнопки числа раундов (очков для победы) ---

    public void plusrounds()
    {
        gamemanager.targetscore = Mathf.Clamp(gamemanager.targetscore + 1, 1, 10);
        updateroundsui();
    }

    public void minusrounds()
    {
        gamemanager.targetscore = Mathf.Clamp(gamemanager.targetscore - 1, 1, 10);
        updateroundsui();
    }

    // --- кнопки сложности модификаторов ---

    public void nextmod()
    {
        gamemanager.moddifficulty = (gamemanager.moddifficulty + 1) % modnames.Length;
        updatemodui();
    }

    public void prevmod()
    {
        gamemanager.moddifficulty = (gamemanager.moddifficulty - 1 + modnames.Length) % modnames.Length;
        updatemodui();
    }

    void updateskins()
    {
        if (skins == null || skins.Length == 0) return;

        p1index = Mathf.Clamp(p1index, 0, skins.Length - 1);
        p2index = Mathf.Clamp(p2index, 0, skins.Length - 1);

        p1skin = skins[p1index];
        p2skin = skins[p2index];

        if (p1bodypreview != null && p1skin.bodysprite != null) p1bodypreview.sprite = p1skin.bodysprite;
        if (p1armpreview != null && p1skin.armsprite != null) p1armpreview.sprite = p1skin.armsprite;
        if (p1nametext != null) p1nametext.text = p1skin.skinname;

        if (p2bodypreview != null && p2skin.bodysprite != null) p2bodypreview.sprite = p2skin.bodysprite;
        if (p2armpreview != null && p2skin.armsprite != null) p2armpreview.sprite = p2skin.armsprite;
        if (p2nametext != null) p2nametext.text = p2skin.skinname;
    }

    void updateroundsui()
    {
        if (roundstext != null)
        {
            roundstext.text = "Побед для матча: " + gamemanager.targetscore;
        }
    }

    void updatemodui()
    {
        gamemanager.moddifficulty = Mathf.Clamp(gamemanager.moddifficulty, 0, modnames.Length - 1);

        if (modtext != null)
        {
            modtext.text = modnames[gamemanager.moddifficulty];
        }
    }
}