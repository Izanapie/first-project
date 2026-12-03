using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class menu : MonoBehaviour
{
    [Header("панели меню")]
    public GameObject mainpanel; // главная (Играть / Настройки / Выход)
    public GameObject setuppanel; // выбор скинов, раундов и модов
    public GameObject settingspanel;// настройки звука и сплитскрина

    [Header("настройки")]
    public Slider volumeslider;// ползунок громкости

    public Image horizbtnimage;
    public Image vertbtnimage;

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
    }

    // звук и сплитскрин 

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

    void updatesplitbuttons()           // [*] подсветка активной кнопки и затемнение второй
    {
        Color active = Color.white;
        Color inactive = new Color(0.45f, 0.45f, 0.45f, 1f);

        if (horizbtnimage != null)
            horizbtnimage.color = splitscreen.horizontal ? active : inactive;

        if (vertbtnimage != null)
            vertbtnimage.color = !splitscreen.horizontal ? active : inactive;
    }

    public void quitgame()
    {
        Application.Quit();
    }
}