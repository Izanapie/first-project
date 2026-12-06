using UnityEngine;
using UnityEngine.InputSystem;

public class mapskip : MonoBehaviour
{
    public float holdtime = 2.5f;
    private float timer = 0f;
    private bool skipping = false;

    void Update()
    {
        if (skipping || Keyboard.current == null) return;

        if (Keyboard.current.rKey.isPressed)
        {
            timer += Time.unscaledDeltaTime;
            if (timer >= holdtime)
            {
                skipping = true;
                gamemanager.loadnextmap();
            }
        }
        else
        {
            timer = 0f;
        }
    }
}