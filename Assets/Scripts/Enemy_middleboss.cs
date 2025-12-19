
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy_middleboss : MonoBehaviour
{
    public static int enemy_hp = 2000;
    public static int enemy_attackpower = 60;
    public static int enemyturn = 0;
    private bool attack = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy_hp = 2000;
        enemy_attackpower = 60;
    }

    // Update is called once per frame
    void Update()
    {
        if (Encounter.type == 2)
        {
            gameObject.tag = "Fighting";
        }
        else
        {
            gameObject.tag = "Enemy_middleboss";
        }
        enemyturn = Button_Target.turn % 2;
        Debug.Log(Player.hp_delta.ToString());
        Debug.Log("enemyturn:" + enemyturn + " tag:" + gameObject.tag);
        enemyturn = Button_Target.turn % 2;
        if(Skill2.skill2_on == false && this.gameObject.tag == "Fighting" && enemyturn == 1)
        {
            enemy_attackpower = enemy_attackpower + enemyturn * 10;
        }
        else if ((Skill2.skill2_on == true || enemyturn == 0)&& this.gameObject.tag == "Fighting")
        {
            Button_Target.turn += 0;
        }

        if (enemyturn == 1 && this.gameObject.tag == "Fighting" && attack == false)
        {
            Player.hp_delta = enemy_attackpower;
            attack = true;
            return;

        }
        if (Skill2.skill2_on == false && enemyturn == 0 && this.gameObject.tag == "Fighting" && attack == true)
        {

        }
        else if (Skill2.skill2_on == true && enemyturn == 1 && this.gameObject.tag == "Fighting" && attack == true)
        {
            Skill2.skill2_on = false;

        }
        if (attack == true)
        {
            Button_Target.turn += 1;
            attack = false;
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
