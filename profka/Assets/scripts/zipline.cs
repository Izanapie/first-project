using UnityEngine;
using System.Collections;

public class zipline : MonoBehaviour
{
    public Transform startpoint;// начало троса 
    public Transform endpoint;// конец троса 
    public float speed = 10f;// скорость скольжения
    public float hangoffset = 0.8f;// насколько ниже троса висит тело, чтобы руки касались каната

    void OnTriggerEnter2D(Collider2D other)
    {
        movement m = other.GetComponentInParent<movement>();
        if (m == null || !m.enabled) return;

        gunscript gun = m.GetComponentInChildren<gunscript>();
        if (gun != null && gun.onzipline) return; // уже едет

        StartCoroutine(Ride(m, gun));
    }

    IEnumerator Ride(movement m, gunscript gun)
    {
        health h = m.GetComponent<health>();
        Rigidbody2D rb = m.rb;
        float oldgrav = rb.gravityScale;
        bool oldfreeze = rb.freezeRotation;

        // вычисляем точку на тросе, где игрок запрыгнул
        Vector2 line = endpoint.position - startpoint.position;
        float dist = line.magnitude;
        float t = Mathf.Clamp01(Vector2.Dot((Vector2)m.transform.position - (Vector2)startpoint.position, line) / (dist * dist));
        if (t >= 0.95f) yield break;

        m.enabled = false;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;     
        rb.freezeRotation = true;   
        rb.MoveRotation(0f);
        m.transform.rotation = Quaternion.identity;
        if (gun != null) gun.setzipline(true);

        while (t < 1f)
        {
            if (h != null && h.dead) break; // умер на тросе
            if (gun != null && !gun.onzipline) break;// выстрелил 

            t += (speed / dist) * Time.fixedDeltaTime;
            Vector3 pos = Vector3.Lerp(startpoint.position, endpoint.position, t) + Vector3.down * hangoffset;
            rb.MovePosition(pos);
            rb.MoveRotation(0f);

            yield return new WaitForFixedUpdate();
        }

        // возвращаем физику и управление
        rb.gravityScale = oldgrav;
        rb.freezeRotation = oldfreeze;
        rb.angularVelocity = 0f;
        if (gun != null) gun.setzipline(false);
        if (h == null || !h.dead) m.enabled = true;

        // лёгкий импульс вперёд, если доехал до конца троса
        if (t >= 1f)
        {
            rb.linearVelocity = line.normalized * (speed * 0.5f);
        }
    }
}