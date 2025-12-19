using UnityEngine;

public class Skill3 : MonoBehaviour
{
    private bool clicked = false;
    public static int selected = 0;
    public static int pturn = 0;
    private bool add = false;
    private int lastenemyturn = 0;
    private bool skill3_on = false;
    void Update()
    {
        if (selected == 2)
        {
            add = true;
            if (clicked == true && add == true)
            {
                Player.atk_pure = Player.atk_pure * 2;
                clicked = false;
                selected = 0;
            }
            

        }
        if (pturn == 2)
        {
            Player.atk_pure = Player.atk_pure / 2;
            pturn = 0;
            skill3_on = false;
        }
        if (add == true && skill3_on == true)
        {
            pturn += 1;
            add = false;
        }
        if (Enemy_Jap.enemyturn == 0 && lastenemyturn == 1 && Enemy_Jap.enemyturn == 0)
        {
            add = true;

        }
        else if(lastenemyturn == 0 && Enemy_Jap.enemyturn == 1)
        {
            add = false;
        }
        lastenemyturn = Enemy_Jap.enemyturn;

    }
    public void OnButtonClicked()
    {
        selected = selected + 1;
        clicked = true;
    }
}
