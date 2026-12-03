using UnityEngine;

public class splitscreen : MonoBehaviour
{
    public static bool horizontal = false; // false = лево/право, true = верх/низ

    public Camera cam1;
    public Camera cam2;
    public float baseorthosize = 6.5f;     // базовый зум камеры

    void Start()
    {
        applysplit();
    }

    public void applysplit()
    {
        if (cam1 == null || cam2 == null) return;

        if (horizontal)
        {
            // верх и низ
            cam1.rect = new Rect(0f, 0.5f, 1f, 0.5f);
            cam2.rect = new Rect(0f, 0f, 1f, 0.5f);
        }
        else
        {
            // лево и право
            cam1.rect = new Rect(0f, 0f, 0.5f, 1f);
            cam2.rect = new Rect(0.5f, 0f, 0.5f, 1f);
        }

        // критично: заставляем камеры пересчитать соотношение сторон под новый Rect
        cam1.ResetAspect();
        cam2.ResetAspect();

        // при вертикальном сплите экран узкий — чуть отдаляем камеру, чтобы видеть ямы впереди
        float size = horizontal ? baseorthosize * 0.85f : baseorthosize * 1.25f;
        cam1.orthographicSize = size;
        cam2.orthographicSize = size;
    }
}