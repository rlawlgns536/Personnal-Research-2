using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy_Jap : MonoBehaviour
{
    public static int enemy_hp = 500;
    public static int enemy_attackpower = 20;
    public static int enemyturn = 0;
    public static bool attack_enemy = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy_hp = 500;
    }

    // Update is called once per frame
    void Update()
    {
        enemyturn = Button_Target.turn % 2;
        if (enemyturn == 1 && this.gameObject.tag == "Fighting")
        {
            Player.hp_delta = enemy_attackpower;
            if (Skill2.selected2 != 2)
            {
                Button_Target.turn += 1;
            }
            else if (Skill2.selected2 == 2)
            {
                Button_Target.turn += 1;
                Skill2.skill2_on = false;
            }
        }
        else if (enemyturn == 0)
        {
            Player.hp_delta = 0;
            Button_Target.turn += 0;
        }
        if (Encounter.type == 1)
        {
            gameObject.tag = "Fighting";
        }
        else
        {
            gameObject.tag = "Enemy_Jap";
        }
        if (enemy_hp <= 0)
        {
            GoldSystem.gold += 1000;
            gameObject.tag = "Enemy_Jap";
            Player.hp_delta = 0;
            SceneManager.LoadScene("Village");
        }
    }
}
