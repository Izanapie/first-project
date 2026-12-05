using UnityEngine;

public class helicopter : MonoBehaviour
{
    [Header("винты")]
    public Transform mainrotor; // верхняя лопасть
    public float rotorspeed = 28f; // скорость вращения

    [Header("покачивание в воздухе")]
    public float hoverheight = 0.2f; // амплитуда вверх-вниз
    public float hoverspeed = 2.5f; // плавность зависания

    private Vector3 startpos;
    private float mainwidth;

    void Start()
    {
        startpos = transform.position;
        if (mainrotor != null) mainwidth = mainrotor.localScale.x;
    }

    void Update()
    {
        
        if (mainrotor != null)
        {
            Vector3 s = mainrotor.localScale;
            s.x = Mathf.Cos(Time.time * rotorspeed) * mainwidth;
            mainrotor.localScale = s;
        }


        // лёгкое покачивание
        float offsetY = Mathf.Sin(Time.time * hoverspeed) * hoverheight;
        transform.position = startpos + Vector3.up * offsetY;
    }
}