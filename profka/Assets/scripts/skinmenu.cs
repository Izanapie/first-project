using UnityEngine;
using UnityEngine.UI;

public class skinmenu : MonoBehaviour
{
    // стасик чтобы сохранялось между сценами
    public static int p1skin = 0;
    public static int p2skin = 1;

    [Header("скины и предпросмотр")]
    public Sprite[] skins;        // сюда закинуть все спрайты персов
    public Image p1preview;       // картинка 1 игрока в меню
    public Image p2preview;       // картинка 2 игрока в меню

    void Start()
    {
        updateskins();
    }

    public void nextp1()
    {
        if (skins.Length == 0) return;
        p1skin = (p1skin + 1) % skins.Length;
        updateskins();
    }

    public void prevp1()
    {
        if (skins.Length == 0) return;
        p1skin = (p1skin - 1 + skins.Length) % skins.Length;
        updateskins();
    }

    public void nextp2()
    {
        if (skins.Length == 0) return;
        p2skin = (p2skin + 1) % skins.Length;
        updateskins();
    }

    public void prevp2()
    {
        if (skins.Length == 0) return;
        p2skin = (p2skin - 1 + skins.Length) % skins.Length;
        updateskins();
    }

    void updateskins()
    {
        if (skins == null || skins.Length == 0) return;

        // на случай если скин пока всего один
        p1skin = Mathf.Clamp(p1skin, 0, skins.Length - 1);
        p2skin = Mathf.Clamp(p2skin, 0, skins.Length - 1);

        if (p1preview != null) p1preview.sprite = skins[p1skin];
        if (p2preview != null) p2preview.sprite = skins[p2skin];
    }
}