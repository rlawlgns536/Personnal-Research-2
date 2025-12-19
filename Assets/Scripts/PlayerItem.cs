using UnityEngine;

public class PlayerItem : MonoBehaviour
{
    public static bool woodensword = false; //완
    public static bool stonesword = false; //완
    public static bool iron_shortsword = false; //완
    public static bool iron_sword = false; //완
    public static bool swordofidea = false; //완
    public static bool rags = false; //완
    public static bool featherarmor = false; //완
    public static bool containgironcloths = false; //완
    public static bool ironarmor = false; //완
    public static bool armorofidea = false; //완
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rags = true;
        if (woodensword == true)
        {
            Player.attackpower_add = 90;
        }
        if (stonesword == true)
        {
            Player.attackpower_add = 315;
        }
        if (iron_shortsword == true)
        {
            Player.attackpower_add = 540;
        }
        if (iron_sword == true)
        {
            Player.attackpower_add = 765;
        }
        if (swordofidea == true)
        {
            Player.attackpower_add = 990;
        }
        if (featherarmor == true)
        {
            Player.hp_add = 1120;
        }
        if (rags == true)
        {
            Player.hp_add = 9020;
        }
        if (containgironcloths == true)
        {
            Player.hp_add = 9620;
        }
        if (ironarmor == true)
        {
            Player.hp_add = 10220;
        }
        if (armorofidea == true)
        {
            Player.hp_add = 12400;
        }
    }
}
