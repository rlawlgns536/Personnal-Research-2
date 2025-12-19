using UnityEngine;

public class Skill4 : MonoBehaviour
{
    private float a = 0;
    public static bool clicked2 = false;
    public static int selected2 = 0;
    public static bool skill2_on = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (selected2 == 2)
        {

            if (clicked2 == true && a <= 0.9999)
            {
                clicked2 = false;
                skill2_on = true;
                Player.hp_total = Player.hp_total * 0.01f;
                selected2 = 0;
                a = 0;
            }
            else if (clicked2 == true && a > 0.9999)
            {
                clicked2 = false;
                skill2_on = true;
                Player.atk_pure *= 1000;
                selected2 = 0;
                a = 0;
            }

        }

    }
    public void OnButtonClicked()
    {
        selected2 = selected2 + 1;
        clicked2 = true;
        a = Random.value;
    }
}
