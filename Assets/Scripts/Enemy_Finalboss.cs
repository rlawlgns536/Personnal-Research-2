using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy_Finalboss : MonoBehaviour
{
    public static int enemy_hp = 6000;
    public static int enemy_attackpower = 400;
    public static int enemyturn = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy_hp = 6000;
    }

    // Update is called once per frame
    void Update()
    {
        enemyturn = Button_Target.turn % 2;
        if (enemyturn == 1 && this.gameObject.tag =="Fighting")
        {
            if (Skill2.skill2_on == false)
            {
                if (enemyturn == 1)
                {
                    Player.hp_delta = enemy_attackpower;
                    enemy_attackpower = enemy_attackpower + enemyturn * 30;
                    Button_Target.turn += 1;
                }
                else if (enemyturn == 0)
                {
                    Button_Target.turn += 0;
                }
                    
            }
            

        }
        if (enemy_hp <= 0 && this.gameObject.tag == "Fighting")
        {
            gameObject.tag = "Enemy_FinalBoss";
            Player.hp_delta = 0;
            SceneManager.LoadScene("Start");
        }
        if (Encounter.type == 3)
        {
            gameObject.tag = "Fighting";
        }
        else
        {
            gameObject.tag = "Enemy_FinalBoss";
        }
    }
}
