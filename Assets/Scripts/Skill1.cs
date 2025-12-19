using UnityEngine;

public class Skill1 : MonoBehaviour
{
    private bool clicked = false;
    public static int selected = 0; 
    void Update()
    {
        if (selected == 2)
        {
            
            if (clicked == true)
            {
                Player.atk_pure = Player.atk_pure * 11 / 10;
                clicked = false;
                selected = 0;
            }
            
        }
        
    }
    public void OnButtonClicked()
    {
        selected = selected + 1;
        clicked = true;
    }
}
