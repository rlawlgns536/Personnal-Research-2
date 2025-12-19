
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy_middleboss : MonoBehaviour
{
    public static int enemy_hp = 2000;
    public static int enemy_attackpower = 60;
    public static int enemyturn = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy_hp = 2000;
    }

    // Update is called once per frame
    void Update()
    {
        enemyturn = Button_Target.turn % 2;
        if(Skill2.skill2_on == false && this.gameObject.tag == "Fighting" && enemyturn == 1)
        {
            enemy_attackpower = enemy_attackpower + enemyturn * 10;
        }
        else if ((Skill2.skill2_on == true || enemyturn == 0)&& this.gameObject.tag == "Fighting")
        {
            Button_Target.turn += 0;
        }


        Player.hp_delta = enemy_attackpower;
        if (Skill2.skill2_on == false && enemyturn == 1 && this.gameObject.tag == "Fighting")
        {
            Button_Target.turn += 1;
        }
        else if (Skill2.skill2_on == true && enemyturn == 1 && this.gameObject.tag == "Fighting")
        {
            Button_Target.turn += 1;
            Skill2.skill2_on = false;
        }

    
        if (Encounter.type == 2)
        {
            gameObject.tag = "Fighting";
        }
        else
        {
            gameObject.tag = "Enemy_middleboss";
        }
        if (enemy_hp <= 0)
        {
            GoldSystem.gold += 10000;
            gameObject.tag = "Enemy_middleboss";
            Player.hp_delta = 0;
            SceneManager.LoadScene("Village");
        }
    }
}
