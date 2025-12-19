using UnityEngine;

public class Skill2 : MonoBehaviour
{
    public static bool clicked2 = false;
    public static int selected2 = 0;
    public static bool skill2_on = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (selected2 == 2)
        {

            if (clicked2 == true)
            {
                clicked2 = false;
                skill2_on = true;
                selected2 = 0;
            }

        }

    }
    public void OnButtonClicked()
    {
        selected2 = selected2 + 1;
        clicked2 = true;
    }
}
