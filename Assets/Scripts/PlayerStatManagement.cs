using UnityEngine;

public class PlayerStatManagement : MonoBehaviour
{
    public static int gold = 0;
    public static void HpManagement()
    {
        if (Enemy_Jap.attack_enemy == true)
        {
            Player.hp_total = Player.hp_total - Enemy_Jap.enemy_attackpower;
        }
    }
    public static void MpManagement()
    {

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
