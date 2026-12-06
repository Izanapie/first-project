using UnityEngine;
using UnityEngine.UI;

public class menu : MonoBehaviour
{
    [Header("панели меню")]
    public GameObject mainpanel;// главная (Играть / Настройки / Выход)
    public GameObject setuppanel;// выбор скинов, раундов и модов
    public GameObject settingspanel;// настройки звука и сплитскрина

    [Header("настройки")]
    public Slider volumeslider; // ползунок громкости
    public Button horizbtn;// кнопка "Горизонтальный"
    public Button vertbtn; // кнопка "Вертикальный"

    void Start()
    {
        Time.timeScale = 1f;
        openmain();

        if (volumeslider != null)
        {
            volumeslider.value = AudioListener.volume;
        }

        updatesplitbuttons();
    }

    // --- переключение вкладок ---

    public void openmain()
    {
        if (mainpanel != null) mainpanel.SetActive(true);
        if (setuppanel != null) setuppanel.SetActive(false);
        if (settingspanel != null) settingspanel.SetActive(false);
    }

    public void opensetup()
    {
        if (mainpanel != null) mainpanel.SetActive(false);
        if (setuppanel != null) setuppanel.SetActive(true);
        if (settingspanel != null) settingspanel.SetActive(false);
    }

    public void opensettings()
    {
        if (mainpanel != null) mainpanel.SetActive(false);
        if (setuppanel != null) setuppanel.SetActive(false);
        if (settingspanel != null) settingspanel.SetActive(true);
        updatesplitbuttons();
    }

    // --- звук и сплитскрин ---

    public void setvolume(float vol)
    {
        AudioListener.volume = vol;
    }

    public void sethorizontal()
    {
        splitscreen.horizontal = true;
        updatesplitbuttons();
    }

    public void setvertical()
    {
        splitscreen.horizontal = false;
        updatesplitbuttons();
    }

    void updatesplitbuttons()
    {
        setbuttonstate(horizbtn, splitscreen.horizontal);
        setbuttonstate(vertbtn, !splitscreen.horizontal);
    }

    void setbuttonstate(Button btn, bool isselected)
    {
        if (btn == null) return;

        Color normal = Color.white;
        Color darkened = new Color(0.45f, 0.45f, 0.45f, 1f);

        btn.interactable = !isselected;

        if (btn.image != null)
        {
            btn.image.color = isselected ? darkened : normal;
        }

        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
        cb.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        cb.disabledColor = Color.white;
        btn.colors = cb;
    }

    public void quitgame()
    {
        Application.Quit();
    }
}