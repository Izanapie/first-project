using UnityEngine;

public class skinload : MonoBehaviour
{
    public bool player1 = true;             // галочка = 1 игрок, снята = 2 игрок
    public SpriteRenderer bodyrenderer;     // спрайт тела
    public SpriteRenderer[] armrenderers;   // сюда перетащить обе руки 

    void Start()
    {
        if (bodyrenderer == null) bodyrenderer = GetComponent<SpriteRenderer>();

        SkinData data = player1 ? matchsetup.p1skin : matchsetup.p2skin;
        if (data == null) return;

        if (bodyrenderer != null && data.bodysprite != null)
        {
            bodyrenderer.sprite = data.bodysprite;
        }

        if (armrenderers != null && data.armsprite != null)
        {
            for (int i = 0; i < armrenderers.Length; i++)
            {
                if (armrenderers[i] != null)
                {
                    armrenderers[i].sprite = data.armsprite;
                }
            }
        }
    }
}