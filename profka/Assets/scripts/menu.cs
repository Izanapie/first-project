using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class menu : MonoBehaviour
{
    [Header("панели меню")]
    public GameObject mainpanel;        // главная (Играть / Настройки / Выход)
    public GameObject setuppanel;       // выбор скинов, раундов и модов
    public GameObject settingspanel;    // настройки звука и сплитскрина

    [Header("настройки")]
    public Slider volumeslider;         // ползунок громкости
    public TMP_Text splittext;          // текст на кнопке режима камеры

    void Start()
    {
        Time.timeScale = 1f;
        openmain();

        if (volumeslider != null)
        {
            volumeslider.value = AudioListener.volume;
        }

        updatesplittext();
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
    }

    // --- звук и сплитскрин ---

    public void setvolume(float vol)
    {
        AudioListener.volume = vol;
    }

    public void togglesplit()
    {
        splitscreen.horizontal = !splitscreen.horizontal;
        updatesplittext();
    }

    void updatesplittext()
    {
        if (splittext != null)
        {
            splittext.text = splitscreen.horizontal
                ? "Экран: Горизонтальный"
                : "Экран: Вертикальный";
        }
    }

    public void quitgame()
    {
        Application.Quit();
    }
}