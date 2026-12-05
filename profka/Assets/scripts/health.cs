using UnityEngine;
using System.Collections;

public class health : MonoBehaviour
{
    public int maxhealth = 100;
    private int curhealth;

    [Header("звук")]
    public AudioSource sfx;
    public AudioClip deathsound;

    private Vector3 spawnPosition;
    private movement moveScript;
    private Rigidbody2D rb;
    [HideInInspector] public bool dead = false;
    [HideInInspector] public bool oneshot = false;

    void Start()
    {
        curhealth = oneshot ? 1 : maxhealth;
        spawnPosition = transform.position; //  стартовая точка респавна
        moveScript = GetComponent<movement>();
        rb = GetComponent<Rigidbody2D>();
        if (sfx == null) sfx = GetComponent<AudioSource>();
    }

    public void setcheckpoint(Vector3 pos)
    {
        spawnPosition = pos; // смена чекпоинта при условиях
    }

    public void takedamage(int amount, float respawndelay = 2f)
    {
        if (dead) return;

        curhealth -= amount;

        if (curhealth <= 0)
        {
            dead = true;
            gunscript gun = GetComponentInChildren<gunscript>(); 
            if (gun != null) gun.dropweapon();
            StartCoroutine(DieAndRespawn(respawndelay));
        }
    }

    private IEnumerator DieAndRespawn(float respawndelay)
    {
        dead = true;

        if (sfx != null && deathsound != null)
        {
            sfx.PlayOneShot(deathsound);
        }

        // труп не двигается сам по себе
        if (moveScript != null) moveScript.enabled = false;

        // смэрть падение
        rb.AddForce(Vector2.up * 6f, ForceMode2D.Impulse);
        rb.AddTorque(25f, ForceMode2D.Impulse);

        yield return new WaitForSeconds(respawndelay); // респавн через респавнделей

        // респавно
        transform.position = spawnPosition;
        rb.position = spawnPosition;
        transform.rotation = Quaternion.identity;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        curhealth = maxhealth;
        curhealth = oneshot ? 1 : maxhealth;
        if (moveScript != null) moveScript.enabled = true;
        dead = false;
    }
}