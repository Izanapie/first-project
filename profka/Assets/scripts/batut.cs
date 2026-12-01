using UnityEngine;

public class batut : MonoBehaviour
{
    [Header("настройки батута")]
    public float bounceforce = 24f;

    [Header("звук")]
    public AudioSource sfx;
    public AudioClip bouncesound;

    private float nextsoundtime = 0f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ищем игрока целиком, чтобы подкинуть именно тело, а не только руку
        movement m = collision.gameObject.GetComponentInParent<movement>();
        Rigidbody2D rb = (m != null && m.rb != null) ? m.rb : collision.rigidbody;

        if (rb == null) return;

        Vector2 dir = transform.up;

        // если батут стоит ровно  сохраняем разгон игрока по X и кидаем вверх
        if (Mathf.Abs(dir.x) < 0.05f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceforce);
        }
        else
        {
            // если батут повёрнут под углом выстреливаем строго по его направлению
            rb.linearVelocity = dir * bounceforce;
        }

        if (sfx != null && bouncesound != null && Time.time >= nextsoundtime)
        {
            sfx.PlayOneShot(bouncesound);
            nextsoundtime = Time.time + 0.08f; // чтобы звук не двоился от двух коллайдеров
        }
    }
}