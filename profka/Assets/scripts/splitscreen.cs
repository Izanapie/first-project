using UnityEngine;
using UnityEngine.InputSystem;

public class splitscreen : MonoBehaviour
{
    // static чтобы в меню использовать
    public static bool horizontal = false;

    [Header("камеры игроков")]
    public Camera cam1;
    public Camera cam2;

    [Header("зум для режимов")]
    public float vertsize = 6.5f;   // зум вертикального режима
    public float horizsize = 5f;    // зум горизонтального режима

    [Header("разделитель")]
    public GameObject vertline;     // вертикаль
    public GameObject horizline;    // горизонталь

    void Start()
    {
        applysplit();
    }

    void Update()
    {
        // на таб менять режим, пока для теста, дальше хз
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            horizontal = !horizontal;
            applysplit();
        }
    }

    public void applysplit()
    {
        if (cam1 == null || cam2 == null) return;

        if (!horizontal)
        {
            // вертикальный сплит 
            cam1.rect = new Rect(0f, 0f, 0.5f, 1f);
            cam2.rect = new Rect(0.5f, 0f, 0.5f, 1f);
            cam1.orthographicSize = vertsize;
            cam2.orthographicSize = vertsize;
        }
        else
        {
            // горизонтальный сплит 
            cam1.rect = new Rect(0f, 0.5f, 1f, 0.5f);
            cam2.rect = new Rect(0f, 0f, 1f, 0.5f);
            cam1.orthographicSize = horizsize;
            cam2.orthographicSize = horizsize;
        }

        if (vertline != null) vertline.SetActive(!horizontal);
        if (horizline != null) horizline.SetActive(horizontal);
    }
}